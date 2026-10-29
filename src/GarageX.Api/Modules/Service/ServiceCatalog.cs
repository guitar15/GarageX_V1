// File role: Service catalog drafts, snapshots, availability and price history.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Service;

public sealed class ServiceDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string UnitCode { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal? StandardHours { get; set; }
    public bool Enabled { get; set; } = true;
    public int Version { get; set; } = 1;
    public DateTime UpdatedUtc { get; set; }
}
public sealed class ServicePriceDraft
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid ServiceId { get; set; }
    public int Revision { get; set; }
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
    public string UnitCode { get; set; } = "";
    public DateTime EffectiveFromUtc { get; set; }
    public DateTime? EffectiveToUtc { get; set; }
    public string Reason { get; set; } = "";
    public Guid CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
}
public sealed record ServiceInput(string Code, string Name, string? Description, string UnitCode,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? StandardHours, bool Enabled, int Version, string Reason);
public sealed record ServicePriceInput([property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Amount,
    string Currency, string EffectiveFrom, string? EffectiveTo, int Version, string Reason);

public sealed record ServiceRequestSnapshot(Guid Id, int Version, string Code, string Name, string UnitCode, decimal? StandardHours);
public static class ServiceCatalog
{
    /// <summary>Capture service details used by a repair request.</summary>
    public static async Task<ServiceRequestSnapshot[]> RequestSnapshots(AppDbContext db, Guid company, Guid[] ids)
    {
        var rows = await db.Set<ServiceDefinition>().Where(x => x.CompanyId == company && x.Enabled && ids.Contains(x.Id))
            .Select(x => new ServiceRequestSnapshot(x.Id,x.Version,x.Code,x.Name,x.UnitCode,x.StandardHours)).ToArrayAsync();
        if(rows.Length != ids.Length) throw new ApiError(400,"SERVICE_UNAVAILABLE");
        return rows;
    }
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var service = model.Entity<ServiceDefinition>(); service.ToTable("ServiceDefinitions"); service.HasKey(x => x.Id);
        service.HasAlternateKey(x => new { x.CompanyId, x.Id }); service.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        service.HasOne<CompanyRecord>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        service.Property(x => x.Code).HasMaxLength(32); service.Property(x => x.Name).HasMaxLength(160);
        service.Property(x => x.Description).HasMaxLength(1000); service.Property(x => x.UnitCode).HasMaxLength(16);
        service.Property(x => x.StandardHours).HasPrecision(8, 4); service.Property(x => x.Version).IsConcurrencyToken();
        var price = model.Entity<ServicePriceDraft>(); price.ToTable("ServicePriceDrafts"); price.HasKey(x => x.Id);
        price.HasOne<ServiceDefinition>().WithMany().HasForeignKey(x => new { x.CompanyId, x.ServiceId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        price.HasIndex(x => new { x.CompanyId, x.ServiceId, x.Revision }).IsUnique();
        price.Property(x => x.Amount).HasPrecision(18, 4); price.Property(x => x.Currency).HasMaxLength(3);
        price.Property(x => x.UnitCode).HasMaxLength(16); price.Property(x => x.Reason).HasMaxLength(500);
    }
    /// <summary>Require a bounded explanation for a service change.</summary>
    private static bool ValidReason(string? reason) => !string.IsNullOrWhiteSpace(reason) && reason.Length <= 500;
    /// <summary>Parse an explicit timestamp for a service event.</summary>
    internal static bool TryTime(string? value, out DateTimeOffset time)
    {
        time = default;
        return value is not null && value.Length <= 40 && Regex.IsMatch(value, @"(Z|[+-]\d{2}:\d{2})$") && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        ServicePriceSimulation.Map(app);
        var routes = app.MapGroup("/api/service/catalog").RequireAuthorization();
        routes.MapGet("/{id:guid}", async (Guid id,HttpContext http,AppDbContext db,ScopeService scopes) => {
            var scope=await scopes.Require(http,permission:"services.read");var item=await db.Set<ServiceDefinition>().AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId);return item is null?Results.NotFound():Results.Ok(item);
        });
        routes.MapGet("", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search, bool? disabled) =>
        {
            var scope = await scopes.Require(http, permission: "services.read"); var number = page ?? 1; var size = pageSize ?? 20; var term = search?.Trim() ?? "";
            if (number is < 1 or > 100000 || size is < 1 or > 100 || term.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var query = db.Set<ServiceDefinition>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.Enabled == !(disabled ?? false));
            if (term.Length > 0) query = query.Where(x => x.Code.Contains(term) || x.Name.Contains(term));
            return Results.Ok(new { items = await query.OrderBy(x => x.Code).Skip((number - 1) * size).Take(size).ToListAsync(), total = await query.CountAsync() });
        });
        routes.MapPost("", (ServiceInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) => Save(null, input, http, db, scopes, sessions));
        routes.MapPut("/{id:guid}", (Guid id, ServiceInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) => Save(id, input, http, db, scopes, sessions));
        routes.MapGet("/{id:guid}/prices", async (Guid id, HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize) =>
        {
            var scope = await scopes.Require(http, permission: "services.read"); var number = page ?? 1; var size = pageSize ?? 20;
            if (number is < 1 or > 100000 || size is < 1 or > 100) return ApiError.Result(400, "VALIDATION_FAILED");
            if (!await db.Set<ServiceDefinition>().AnyAsync(x => x.CompanyId == scope.User.CompanyId && x.Id == id)) return Results.NotFound();
            var query = db.Set<ServicePriceDraft>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.ServiceId == id);
            return Results.Ok(new { items = await query.OrderByDescending(x => x.Revision).Skip((number - 1) * size).Take(size).ToListAsync(), total = await query.CountAsync() });
        });
        routes.MapPost("/{id:guid}/prices", async (Guid id, ServicePriceInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, companyAdmin: true, permission: "services.write");
            var service = await db.Set<ServiceDefinition>().SingleOrDefaultAsync(x => x.CompanyId == scope.User.CompanyId && x.Id == id);
            if (service is null) return Results.NotFound();
            if (service.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
            if (!service.Enabled) return ApiError.Result(409, "SERVICE_DISABLED");
            DateTimeOffset? until = null;
            if (!string.IsNullOrEmpty(input.EffectiveTo)) { if (!TryTime(input.EffectiveTo, out var end)) return ApiError.Result(400, "VALIDATION_FAILED"); until = end; }
            if (input.Amount <= 0 || input.Amount >= 100000000000000m || decimal.Round(input.Amount, 4) != input.Amount || !DraftEndpoints.ValidCurrency(input.Currency)
                || !TryTime(input.EffectiveFrom, out var from) || (until.HasValue && until <= from) || !ValidReason(input.Reason)) return ApiError.Result(400, "VALIDATION_FAILED");
            var revision = (await db.Set<ServicePriceDraft>().Where(x => x.CompanyId == scope.User.CompanyId && x.ServiceId == id).MaxAsync(x => (int?)x.Revision) ?? 0) + 1;
            var price = new ServicePriceDraft { CompanyId = scope.User.CompanyId, ServiceId = id, Revision = revision, Amount = input.Amount, Currency = input.Currency,
                UnitCode = service.UnitCode, EffectiveFromUtc = from.UtcDateTime, EffectiveToUtc = until?.UtcDateTime, Reason = input.Reason.Trim(), CreatedBy = scope.User.Id, CreatedUtc = sessions.Now };
            db.Add(price); service.Version++; service.UpdatedUtc = sessions.Now;
            sessions.Audit(scope.User, "ServicePriceDraft.Created", price.Id.ToString(), null, JsonSerializer.Serialize(price));
            await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Ok(new { price, serviceVersion = service.Version });
        });
    }
    /// <summary>Validate and save an authorized scoped record, including concurrency and audit checks.</summary>
    private static async Task<IResult> Save(Guid? id, ServiceInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
        var scope = await scopes.Require(http, write: true, companyAdmin: true, permission: "services.write");
        if (!id.HasValue) input = input with { Code = await AutomaticCode.Create(db.Set<ServiceDefinition>().Where(x => x.CompanyId == scope.User.CompanyId).Select(x => x.Code), "SVC") };
        if (!AuthEndpoints.ValidCode(input.Code) || !AuthEndpoints.ValidName(input.Name) || (input.Description?.Length ?? 0) > 1000
            || input.UnitCode is not ("VISIT" or "HOUR" or "JOB") || (input.StandardHours is { } hours && (hours < 0 || hours >= 10000 || decimal.Round(hours, 4) != hours)) || !ValidReason(input.Reason)) return ApiError.Result(400, "VALIDATION_FAILED");
        var service = id.HasValue ? await db.Set<ServiceDefinition>().SingleOrDefaultAsync(x => x.CompanyId == scope.User.CompanyId && x.Id == id) : new ServiceDefinition { CompanyId = scope.User.CompanyId, Code = input.Code.ToUpperInvariant() };
        if (service is null) return Results.NotFound();
        if (id.HasValue && service.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
        if (service.Code != input.Code.ToUpperInvariant()) return ApiError.Result(400, "SERVICE_CODE_IMMUTABLE");
        if (await db.Set<ServiceDefinition>().AnyAsync(x => x.CompanyId == scope.User.CompanyId && x.Code == service.Code && x.Id != service.Id)) return ApiError.Result(409, "CODE_EXISTS");
        var before = id.HasValue ? JsonSerializer.Serialize(service) : null;
        service.Name = input.Name.Trim(); service.Description = input.Description?.Trim() ?? ""; service.UnitCode = input.UnitCode; service.StandardHours = input.StandardHours;
        if(service.Enabled&&!input.Enabled&&await db.Set<GarageX.Api.Modules.Cms.PromotionDraft>().AnyAsync(x=>x.ServiceId==service.Id&&x.CompanyId==scope.User.CompanyId&&!x.Archived))return ApiError.Result(409,"MASTER_IN_USE");
        service.Enabled = input.Enabled; service.UpdatedUtc = sessions.Now; if (id.HasValue) service.Version++; else db.Add(service);
        sessions.Audit(scope.User, id.HasValue ? "Service.Updated" : "Service.Created", service.Id.ToString(), null, JsonSerializer.Serialize(new { before, after = service, reason = input.Reason.Trim() }));
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Results.Ok(service);
    }
}
