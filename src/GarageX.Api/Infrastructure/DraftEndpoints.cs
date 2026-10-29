// File role: Reusable scoped CRUD endpoints for owner-controlled draft master records.
using System.Text.Json;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Infrastructure;

public static class DraftEndpoints
{
    /// <summary>Accept only supported currency codes for draft validation.</summary>
    public static bool ValidCurrency(string? value) => value is "THB" or "USD" or "EUR";
    /// <summary>Build a company- or branch-filtered query for the current caller.</summary>
    private static IQueryable<T> Scoped<T>(AppDbContext db, AccessScope scope, bool companyWide) where T : DraftRecord
    {
        var query = db.Set<T>().Where(x => x.CompanyId == scope.User.CompanyId);
        return companyWide ? query : query.Where(x => EF.Property<Guid>(x, "BranchId") == scope.BranchId);
    }
    /// <summary>Build generic scoped list, detail, create, update and archive routes for a draft owner.</summary>
    public static void MapDraftEndpoints<T, TInput>(this WebApplication app, string path, bool companyWide, Func<TInput, bool> validate, Action<T, TInput> apply, Func<AppDbContext, AccessScope, TInput, Task<bool>>? validateReferences = null,
        Func<T,TInput,bool>? validateChange = null, Func<AppDbContext,AccessScope,T,Task<bool>>? canArchive = null, bool immutableCode = true, bool redactAudit = false, string? permission = null,
        Func<AppDbContext,AccessScope,T,TInput,Task<bool>>? validateReferencesChange = null)
        where T : DraftRecord, new() where TInput : IDraftInput
    {
        permission ??= path switch { "/api/accounting/accounts"=>"accounts", "/api/tax/policies"=>"taxes", "/api/pricing/discount-policies"=>"discounts", "/api/billing/credit-policies"=>"credits", "/api/approvals/routes"=>"approvals", _=>null };
        var routes = app.MapGroup(path).RequireAuthorization();
        routes.MapGet("", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search, bool? archived) =>
        {
            var scope = await scopes.Require(http, permission: permission is null ? null : permission + ".read");
            var number = page ?? 1; var size = pageSize ?? 20;
            if (number < 1 || number > 100000 || size < 1 || size > 100 || search?.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var query = Scoped<T>(db, scope, companyWide).AsNoTracking().Where(x => x.Archived == (archived ?? false));
            if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
            var total = await query.CountAsync();
            var items = await query.OrderBy(x => x.Code).Skip((number - 1) * size).Take(size).ToListAsync();
            return Results.Ok(new { items, total, page = number, pageSize = size });
        });
        routes.MapGet("/{id:guid}", async (Guid id, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, permission: permission is null ? null : permission + ".read");
            var entity = await Scoped<T>(db, scope, companyWide).AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            return entity is null ? Results.NotFound() : Results.Ok(entity);
        });
        routes.MapGet("/{id:guid}/archive-preview", async (Guid id, int version, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, write: true, companyAdmin: companyWide, permission: permission is null ? null : permission + ".archive");
            var entity = await Scoped<T>(db, scope, companyWide).AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && !x.Archived);
            if (entity is null) return Results.NotFound();
            if (entity.Version != version) return ApiError.Result(409, "VERSION_CONFLICT");
            var allowed = canArchive is null || await canArchive(db, scope, entity);
            return Results.Ok(new { entity.Id, entity.Version, canArchive = allowed, blockerCode = allowed ? null : "MASTER_IN_USE" });
        });
        Func<TInput, HttpContext, AppDbContext, ScopeService, SessionService, Task<IResult>> create = async (input, http, db, scopes, sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, companyAdmin: companyWide, permission: permission is null ? null : permission + ".write");
            var code = await AutomaticCode.Create(Scoped<T>(db, scope, companyWide).Select(x => x.Code), "AUTO");
            if (!AuthEndpoints.ValidCode(code) || !AuthEndpoints.ValidName(input.Name) || !validate(input) || (validateReferences is not null && !await validateReferences(db, scope, input))) return ApiError.Result(400, "VALIDATION_FAILED");
            var entity = new T { CompanyId = scope.User.CompanyId, Code = code.ToUpperInvariant(), Name = input.Name.Trim(), UpdatedUtc = sessions.Now };
            if (entity is IBranchDraft branch) branch.BranchId = scope.BranchId;
            apply(entity, input);
            if (validateReferencesChange is not null && !await validateReferencesChange(db, scope, entity, input)) return ApiError.Result(400, "VALIDATION_FAILED");
            db.Add(entity);
            sessions.Audit(scope.User, typeof(T).Name + ".Created", entity.Id.ToString(), companyWide ? null : scope.BranchId, redactAudit ? JsonSerializer.Serialize(new {entity.Id,entity.Version}) : JsonSerializer.Serialize(entity));
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Created(path + "/" + entity.Id, entity);
        };
        routes.MapPost("", create);
        Func<Guid, TInput, HttpContext, AppDbContext, ScopeService, SessionService, Task<IResult>> update = async (id, input, http, db, scopes, sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, companyAdmin: companyWide, permission: permission is null ? null : permission + ".write");
            var entity = await Scoped<T>(db, scope, companyWide).SingleOrDefaultAsync(x => x.Id == id && !x.Archived);
            if (entity is null) return Results.NotFound();
            if (entity.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
            if ((immutableCode && entity.Code != input.Code?.ToUpperInvariant()) || (validateChange is not null && !validateChange(entity,input))) return ApiError.Result(409, "MASTER_IDENTITY_LOCKED");
            if (!AuthEndpoints.ValidCode(input.Code) || !AuthEndpoints.ValidName(input.Name) || !validate(input) || (validateReferences is not null && !await validateReferences(db, scope, input))) return ApiError.Result(400, "VALIDATION_FAILED");
            if (validateReferencesChange is not null && !await validateReferencesChange(db, scope, entity, input)) return ApiError.Result(400, "VALIDATION_FAILED");
            var before = JsonSerializer.Serialize(entity);
            entity.Code = input.Code.ToUpperInvariant(); entity.Name = input.Name.Trim(); entity.Version++; entity.UpdatedUtc = sessions.Now; apply(entity, input);
            sessions.Audit(scope.User, typeof(T).Name + ".Updated", id.ToString(), companyWide ? null : scope.BranchId, redactAudit ? JsonSerializer.Serialize(new {entity.Id,entity.Version}) : JsonSerializer.Serialize(new { before, after = entity }));
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Ok(entity);
        };
        routes.MapPut("/{id:guid}", update);
        routes.MapDelete("/{id:guid}", async (Guid id, int version, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, companyAdmin: companyWide, permission: permission is null ? null : permission + ".archive");
            var entity = await Scoped<T>(db, scope, companyWide).SingleOrDefaultAsync(x => x.Id == id && !x.Archived);
            if (entity is null) return Results.NotFound();
            if (entity.Version != version) return ApiError.Result(409, "VERSION_CONFLICT");
            if (canArchive is not null && !await canArchive(db,scope,entity)) return ApiError.Result(409,"MASTER_IN_USE");
            entity.Archived = true; entity.Version++; entity.UpdatedUtc = sessions.Now;
            sessions.Audit(scope.User, typeof(T).Name + ".Archived", id.ToString(), companyWide ? null : scope.BranchId);
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.NoContent();
        });
    }
}
