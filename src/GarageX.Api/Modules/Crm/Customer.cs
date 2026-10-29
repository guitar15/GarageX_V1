// File role: Customer directory validation, duplicate handling and scoped draft updates.
using System.Net.Mail;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Crm;

public sealed class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string CustomerType { get; set; } = "";
    public string Name { get; set; } = "";
    public string LegalName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    [JsonIgnore] public string NormalizedName { get; set; } = "";
    [JsonIgnore] public string NormalizedPhone { get; set; } = "";
    [JsonIgnore] public string NormalizedEmail { get; set; } = "";
    public bool Active { get; set; } = true;
    public int Version { get; set; } = 1;
    public DateTime UpdatedUtc { get; set; }
}
public sealed record CustomerInput(string Code, string CustomerType, string Name, string? LegalName, string? Phone, string? Email, bool Active, int Version);

public static class CustomerModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var customer = model.Entity<Customer>(); customer.ToTable("CrmCustomers"); customer.HasKey(x => x.Id);
        customer.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        customer.HasIndex(x => new { x.CompanyId, x.NormalizedName });
        customer.HasIndex(x => new { x.CompanyId, x.NormalizedPhone });
        customer.HasIndex(x => new { x.CompanyId, x.NormalizedEmail });
        customer.HasOne<CompanyRecord>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        customer.Property(x => x.Code).HasMaxLength(32); customer.Property(x => x.CustomerType).HasMaxLength(16);
        customer.Property(x => x.Name).HasMaxLength(160); customer.Property(x => x.LegalName).HasMaxLength(160);
        customer.Property(x => x.Phone).HasMaxLength(32); customer.Property(x => x.Email).HasMaxLength(254);
        customer.Property(x => x.NormalizedName).HasMaxLength(160); customer.Property(x => x.NormalizedPhone).HasMaxLength(32);
        customer.Property(x => x.NormalizedEmail).HasMaxLength(254); customer.Property(x => x.Version).IsConcurrencyToken();
    }
    /// <summary>Normalize customer names for duplicate matching.</summary>
    internal static string NormalizeName(string value) => Regex.Replace(value.Trim(), @"\s+", " ").ToUpperInvariant();
    /// <summary>Strip phone formatting for duplicate matching.</summary>
    internal static string NormalizePhone(string value) => Regex.Replace(value, @"[^0-9]", "");
    /// <summary>Check whether this input or session satisfies its current validity rules.</summary>
    internal static bool Valid(CustomerInput input)
    {
        var email = input.Email?.Trim() ?? ""; var phone = input.Phone?.Trim() ?? "";
        return AuthEndpoints.ValidCode(input.Code) && AuthEndpoints.ValidName(input.Name)
            && input.CustomerType is "Individual" or "Organization"
            && (input.LegalName?.Length ?? 0) <= 160 && (input.CustomerType != "Organization" || AuthEndpoints.ValidName(input.LegalName))
            && phone.Length <= 32 && (phone.Length == 0 || (Regex.IsMatch(phone, @"^\+?[0-9 ()-]+$") && NormalizePhone(phone).Length is >= 7 and <= 15))
            && email.Length <= 254 && (email.Length == 0 || (MailAddress.TryCreate(email, out var parsed) && parsed.Address == email));
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes = app.MapGroup("/api/crm/customers").RequireAuthorization();
        routes.MapGet("/{id:guid}", async (Guid id,HttpContext http,AppDbContext db,ScopeService scopes) => {
            var scope=await scopes.Require(http,permission:"customers.read");var item=await db.Set<Customer>().AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId);return item is null?Results.NotFound():Results.Ok(item);
        });
        routes.MapGet("", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search, bool? inactive) =>
        {
            var scope = await scopes.Require(http, permission: "customers.read"); var number = page ?? 1; var size = pageSize ?? 20; var term = search?.Trim() ?? "";
            if (number is < 1 or > 100000 || size is < 1 or > 100 || term.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var query = db.Set<Customer>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.Active == !(inactive ?? false));
            if (term.Length > 0)
            {
                var name = NormalizeName(term); var phone = NormalizePhone(term); var email = term.ToUpperInvariant();
                query = query.Where(x => x.Code.Contains(term) || x.NormalizedName.Contains(name) || x.LegalName.Contains(term) || x.NormalizedEmail.Contains(email) || (phone.Length >= 3 && x.NormalizedPhone.Contains(phone)));
            }
            http.Response.Headers.CacheControl = "no-store";
            return Results.Ok(new { items = await query.OrderBy(x => x.Code).Skip((number - 1) * size).Take(size).ToListAsync(), total = await query.CountAsync() });
        });
        routes.MapPost("", (CustomerInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) => Save(null, input, http, db, scopes, sessions));
        routes.MapPut("/{id:guid}", (Guid id, CustomerInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) => Save(id, input, http, db, scopes, sessions));
    }
    /// <summary>Validate and save an authorized scoped record, including concurrency and audit checks.</summary>
    private static async Task<IResult> Save(Guid? id, CustomerInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
        // Company-wide records follow the existing company-admin write boundary.
        var scope = await scopes.Require(http, write: true, companyAdmin: true, permission: "customers.write");
        if (!id.HasValue) input = input with { Code = await AutomaticCode.Create(db.Set<Customer>().Where(x => x.CompanyId == scope.User.CompanyId).Select(x => x.Code), "CUS") };
        if (!Valid(input)) return ApiError.Result(400, "VALIDATION_FAILED");
        var customer = id.HasValue ? await db.Set<Customer>().SingleOrDefaultAsync(x => x.CompanyId == scope.User.CompanyId && x.Id == id) : new Customer { CompanyId = scope.User.CompanyId, Code = input.Code.ToUpperInvariant() };
        if (customer is null) return Results.NotFound();
        if (id.HasValue && customer.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
        if(customer.Active&&!input.Active&&await Modules.WorkOrders.Intake.HasCustomerWork(db,scope.User.CompanyId,customer.Id))return ApiError.Result(409,"MASTER_IN_USE");
        if (customer.Active&&!input.Active&&await db.Set<CustomerContact>().AnyAsync(x=>x.CustomerId==customer.Id&&x.CompanyId==scope.User.CompanyId&&!x.Archived))return ApiError.Result(409,"MASTER_IN_USE");
        if (id.HasValue && customer.Code != input.Code.ToUpperInvariant()) return ApiError.Result(400, "CUSTOMER_CODE_IMMUTABLE");
        if (await db.Set<Customer>().AnyAsync(x => x.CompanyId == scope.User.CompanyId && x.Code == customer.Code && x.Id != customer.Id)) return ApiError.Result(409, "CUSTOMER_CODE_EXISTS");
        var name = NormalizeName(input.Name); var phone = NormalizePhone(input.Phone ?? ""); var email = (input.Email?.Trim() ?? "").ToUpperInvariant();
        var possibleDuplicate = await db.Set<Customer>().AnyAsync(x => x.CompanyId == scope.User.CompanyId && x.Id != customer.Id && (x.NormalizedName == name || (phone != "" && x.NormalizedPhone == phone) || (email != "" && x.NormalizedEmail == email)));
        var before = new { customer.CustomerType, customer.Active, customer.Version };
        var changedFields = new List<string>();
        if (customer.Name != input.Name.Trim()) changedFields.Add("Name");
        if (customer.LegalName != (input.LegalName?.Trim() ?? "")) changedFields.Add("LegalName");
        if (customer.Phone != (input.Phone?.Trim() ?? "")) changedFields.Add("Phone");
        if (customer.Email != (input.Email?.Trim() ?? "")) changedFields.Add("Email");
        customer.CustomerType = input.CustomerType; customer.Name = input.Name.Trim(); customer.LegalName = input.LegalName?.Trim() ?? "";
        customer.Phone = input.Phone?.Trim() ?? ""; customer.Email = input.Email?.Trim() ?? "";
        customer.NormalizedName = name; customer.NormalizedPhone = phone; customer.NormalizedEmail = email;
        customer.Active = input.Active; customer.UpdatedUtc = sessions.Now;
        if (id.HasValue) customer.Version++; else db.Add(customer);
        // Personal values stay out of the general audit stream; only changed field names are recorded.
        sessions.Audit(scope.User, id.HasValue ? "Customer.Updated" : "Customer.Created", customer.Id.ToString(), null,
            JsonSerializer.Serialize(new { before = id.HasValue ? before : null, after = new { customer.CustomerType, customer.Active, customer.Version }, changedFields }));
        await db.SaveChangesAsync(); await transaction.CommitAsync();
        var result = new { customer, possibleDuplicate };
        return id.HasValue ? Results.Ok(result) : Results.Created($"/api/crm/customers/{customer.Id}", result);
    }
}
