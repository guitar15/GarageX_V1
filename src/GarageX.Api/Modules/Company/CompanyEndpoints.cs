// File role: Company and branch administration with membership validation.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GarageX.Api.Modules.Company;

public sealed record MembershipInput(Guid BranchId, string Role);
public sealed record CreateUserInput(string UserName, string DisplayName, string InitialPassword, bool IsCompanyAdmin, MembershipInput[] Memberships);
public sealed record UpdateUserInput(string DisplayName, bool IsCompanyAdmin, bool Disabled, Guid Version, MembershipInput[] Memberships);
public sealed record BranchInput(string Code, string Name);

public static class CompanyEndpoints
{
    /// <summary>Check proposed user memberships against the company and branch records.</summary>
    private static async Task<bool> ValidMemberships(AppDbContext db, Guid companyId, MembershipInput[]? memberships) =>
        memberships is not null && memberships.Length <= 100 && memberships.Select(x => x.BranchId).Distinct().Count() == memberships.Length && memberships.All(x => x.Role is "Viewer" or "Editor") &&
        await db.Set<BranchRecord>().CountAsync(x => x.CompanyId == companyId && x.Active && memberships.Select(m => m.BranchId).Contains(x.Id)) == memberships.Length;
    /// <summary>Register company and branch administration endpoints.</summary>
    public static void MapCompanyEndpoints(this WebApplication app)
    {
        var routes = app.MapGroup("/api/company").RequireAuthorization();
        routes.MapGet("/users/{id:guid}", async (Guid id, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, companyAdmin: true);
            var user = await db.Set<AppUser>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Id==id)
                .Select(x=>new {x.Id, code=x.UserName, name=x.DisplayName, x.Disabled}).SingleOrDefaultAsync();
            return user is null ? Results.NotFound() : Results.Ok(user);
        });
        routes.MapGet("/users", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search) =>
        {
            var scope = await scopes.Require(http, companyAdmin: true);
            var number = page ?? 1; var size = pageSize ?? 20; var term = search?.Trim() ?? "";
            if (number is < 1 or > 100000 || size is < 1 or > 100 || term.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var query = db.Set<AppUser>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId);
            if (term.Length > 0) query = query.Where(x => x.UserName.Contains(term) || x.DisplayName.Contains(term));
            var total = await query.CountAsync();
            var users = await query.OrderBy(x => x.UserName).ThenBy(x => x.Id).Skip((number - 1) * size).Take(size)
                .Select(x => new { x.Id, x.UserName, x.DisplayName, x.IsCompanyAdmin, x.Disabled, x.MustChangePassword, version = x.SecurityStamp,
                    memberships = db.Set<BranchMembership>().Where(m => m.UserId == x.Id && m.CompanyId == scope.User.CompanyId).Select(m => new { m.BranchId, m.Role }).ToList() }).ToListAsync();
            return Results.Ok(new { items = users, total });
        });
        routes.MapGet("/approvers", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search, Guid? selectedId) =>
        {
            var scope = await scopes.Require(http);
            var number = page ?? 1; var size = pageSize ?? 20; var term = search?.Trim() ?? "";
            if (number is < 1 or > 100000 || size is < 1 or > 100 || term.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var eligible = db.Set<AppUser>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && !x.Disabled && !x.MustChangePassword && (x.IsCompanyAdmin || db.Set<BranchMembership>().Any(m => m.UserId == x.Id && m.CompanyId == scope.User.CompanyId && m.BranchId == scope.BranchId)));
            var selected = await eligible.Where(x => x.Id == selectedId).Select(x => new { x.Id, x.UserName, x.DisplayName }).SingleOrDefaultAsync();
            var query = term.Length == 0 ? eligible : eligible.Where(x => x.UserName.Contains(term) || x.DisplayName.Contains(term));
            var total = await query.CountAsync();
            var items = await query.OrderBy(x => x.DisplayName).ThenBy(x => x.Id).Skip((number - 1) * size).Take(size).Select(x => new { x.Id, x.UserName, x.DisplayName }).ToListAsync();
            return Results.Ok(new { items, total, selected });
        });
        routes.MapPost("/users", async (CreateUserInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions, IPasswordHasher<AppUser> hasher, IOptions<AuthOptions> options) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, companyAdmin: true);
            if (!AuthEndpoints.ValidUserName(input.UserName) || !AuthEndpoints.ValidName(input.DisplayName) || !AuthEndpoints.ValidPassword(input.InitialPassword, options.Value) || !await ValidMemberships(db, scope.User.CompanyId, input.Memberships) || (!input.IsCompanyAdmin && input.Memberships.Length == 0)) return ApiError.Result(400, "VALIDATION_FAILED");
            var user = new AppUser { CompanyId = scope.User.CompanyId, UserName = input.UserName, NormalizedUserName = input.UserName.ToUpperInvariant(), DisplayName = input.DisplayName.Trim(), IsCompanyAdmin = input.IsCompanyAdmin, MustChangePassword = true };
            user.PasswordHash = hasher.HashPassword(user, input.InitialPassword); db.Add(user);
            foreach (var membership in input.Memberships) db.Add(new BranchMembership { UserId = user.Id, CompanyId = user.CompanyId, BranchId = membership.BranchId, Role = membership.Role });
            sessions.Audit(scope.User, "Company.UserCreated", user.Id.ToString(), scope.BranchId);
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Created($"/api/company/users/{user.Id}", new { user.Id });
        });
        routes.MapPut("/users/{id:guid}", async (Guid id, UpdateUserInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, companyAdmin: true);
            if (!AuthEndpoints.ValidName(input.DisplayName) || !await ValidMemberships(db, scope.User.CompanyId, input.Memberships) || (!input.Disabled && !input.IsCompanyAdmin && input.Memberships.Length == 0)) return ApiError.Result(400, "VALIDATION_FAILED");
            if (!await db.Set<AppUser>().AnyAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId)) return Results.NotFound();
            var user = (await AuthEndpoints.LockUser(db, id))!;
            if (user.SecurityStamp != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
            if (user.IsCompanyAdmin && !user.Disabled && (!input.IsCompanyAdmin || input.Disabled) && !await db.Set<AppUser>().AnyAsync(x => x.CompanyId == user.CompanyId && x.Id != id && x.IsCompanyAdmin && !x.Disabled && !x.MustChangePassword)) return ApiError.Result(409, "LAST_ADMIN_REQUIRED");
            user.DisplayName = input.DisplayName.Trim(); user.IsCompanyAdmin = input.IsCompanyAdmin; user.Disabled = input.Disabled; user.SecurityStamp = Guid.NewGuid();
            var retainedBranches=input.Memberships.Select(x=>x.BranchId).ToArray();
            if(!input.IsCompanyAdmin) await db.Set<UserCustomRole>().Where(x=>x.UserId==id && !retainedBranches.Contains(x.BranchId)).ExecuteDeleteAsync();
            await db.Set<BranchMembership>().Where(x => x.UserId == id).ExecuteDeleteAsync();
            foreach (var membership in input.Memberships) db.Add(new BranchMembership { UserId = id, CompanyId = user.CompanyId, BranchId = membership.BranchId, Role = membership.Role });
            await db.Set<LoginSession>().Where(x => x.UserId == id).ExecuteUpdateAsync(update => update.SetProperty(x => x.Revoked, true));
            sessions.Audit(scope.User, "Company.UserAccessChanged", id.ToString(), scope.BranchId, System.Text.Json.JsonSerializer.Serialize(new { input.DisplayName, input.IsCompanyAdmin, input.Disabled, input.Memberships }));
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Ok(new { version = user.SecurityStamp });
        });
        routes.MapPost("/branches", async (BranchInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, companyAdmin: true);
            if (!AuthEndpoints.ValidCode(input.Code) || !AuthEndpoints.ValidName(input.Name)) return ApiError.Result(400, "VALIDATION_FAILED");
            var branch = new BranchRecord { CompanyId = scope.User.CompanyId, Code = input.Code.ToUpperInvariant(), Name = input.Name.Trim() }; db.Add(branch);
            sessions.Audit(scope.User, "Company.BranchCreated", branch.Id.ToString(), scope.BranchId);
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Created($"/api/company/branches/{branch.Id}", new { branch.Id });
        });
        routes.MapGet("/audit", async (HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, companyAdmin: true);
            return Results.Ok(await db.Set<AuditEntry>().Where(x => x.CompanyId == scope.User.CompanyId && (x.BranchId == scope.BranchId || x.BranchId == null)).OrderByDescending(x => x.OccurredUtc).Take(100).Select(x => new { x.Id, x.Action, x.EntityId, x.ActorId, x.Changes, x.OccurredUtc }).ToListAsync());
        });
    }
}
