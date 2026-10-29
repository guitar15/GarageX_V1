// File role: Vehicle records, ownership snapshots and scoped vehicle API.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Crm;

public sealed class VehicleType : DraftRecord { }
public sealed class EnergyType : DraftRecord { }
public sealed record VehicleKindInput(string Code, string Name, int Version) : IDraftInput;
public sealed class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ModelId { get; set; }
    public Guid TypeId { get; set; }
    public Guid EnergyId { get; set; }
    public string? Vin { get; set; }
    public string? Plate { get; set; }
    public string? Province { get; set; }
    public string Name { get; set; } = "";
    public string Code => Plate is null ? Vin! : $"{Plate} {Province}";
    public DateTime CreatedUtc { get; set; }
}
public sealed record VehicleInput(Guid CustomerId, Guid ModelId, Guid TypeId, Guid EnergyId, string? Vin, string? Plate, string? Province);
public sealed record VehicleSnapshot(Guid Id, string Identifier, string Description);
public static class Vehicles
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<VehicleType>("CrmVehicleTypes", true);
        model.ConfigureDraft<EnergyType>("CrmEnergyTypes", true);
        var v = model.Entity<Vehicle>(); v.ToTable("CrmVehicles"); v.HasKey(x => x.Id); v.HasAlternateKey(x => new { x.CompanyId, x.Id });
        v.HasIndex(x => new { x.CompanyId, x.Vin }).IsUnique();
        v.HasIndex(x => new { x.CompanyId, x.Plate, x.Province }).IsUnique();
        v.Property(x => x.Vin).HasMaxLength(17); v.Property(x => x.Plate).HasMaxLength(20); v.Property(x => x.Province).HasMaxLength(80); v.Property(x => x.Name).HasMaxLength(330); v.Ignore(x => x.Code);
        v.HasOne<Customer>().WithMany().HasForeignKey(x => new { x.CompanyId, x.CustomerId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        model.Entity<VehicleModel>().HasAlternateKey(x => new { x.CompanyId, x.Id });
        model.Entity<VehicleType>().HasAlternateKey(x => new { x.CompanyId, x.Id });
        model.Entity<EnergyType>().HasAlternateKey(x => new { x.CompanyId, x.Id });
        v.HasOne<VehicleModel>().WithMany().HasForeignKey(x => new { x.CompanyId, x.ModelId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        v.HasOne<VehicleType>().WithMany().HasForeignKey(x => new { x.CompanyId, x.TypeId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        v.HasOne<EnergyType>().WithMany().HasForeignKey(x => new { x.CompanyId, x.EnergyId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Capture stable vehicle details for a linked transaction.</summary>
    public static async Task<VehicleSnapshot> Snapshot(AppDbContext db, Guid company, Guid id)
    {
        var v = await db.Set<Vehicle>().SingleOrDefaultAsync(x => x.CompanyId == company && x.Id == id) ?? throw new ApiError(400,"VEHICLE_UNAVAILABLE");
        return new(v.Id, v.Code, v.Name);
    }
    /// <summary>Resolve a customer display name within the company.</summary>
    public static async Task<string> CustomerName(AppDbContext db, Guid company, Guid id) =>
        await db.Set<Customer>().Where(x => x.CompanyId == company && x.Id == id && x.Active).Select(x => x.Name).SingleOrDefaultAsync() ?? throw new ApiError(400,"CUSTOMER_UNAVAILABLE");
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<VehicleType,VehicleKindInput>("/api/crm/masters/vehicleTypes",true,i=>true,(e,i)=>{},canArchive:async(db,s,e)=>!await db.Set<Vehicle>().AnyAsync(x=>x.CompanyId==s.User.CompanyId&&x.TypeId==e.Id),immutableCode:true,permission:"vehicleTypes");
        app.MapDraftEndpoints<EnergyType,VehicleKindInput>("/api/crm/masters/energyTypes",true,i=>true,(e,i)=>{},canArchive:async(db,s,e)=>!await db.Set<Vehicle>().AnyAsync(x=>x.CompanyId==s.User.CompanyId&&x.EnergyId==e.Id),immutableCode:true,permission:"energyTypes");
        var routes=app.MapGroup("/api/crm/vehicles").RequireAuthorization();
        routes.MapGet("",async(HttpContext http,AppDbContext db,ScopeService scopes,int? page,int? pageSize,string? search)=>{
            var s=await scopes.Require(http,permission:"vehicles.read");var n=page??1;var size=pageSize??20;var term=search?.Trim()??"";
            if(n is <1 or >100000||size is <1 or >100||term.Length>80)return ApiError.Result(400,"VALIDATION_FAILED");
            var q=db.Set<Vehicle>().AsNoTracking().Where(x=>x.CompanyId==s.User.CompanyId);
            if(term!="")q=q.Where(x=>(x.Vin!=null&&x.Vin.Contains(term))||(x.Plate!=null&&x.Plate.Contains(term))||x.Name.Contains(term));
            return Results.Ok(new{items=await q.OrderByDescending(x=>x.CreatedUtc).ThenBy(x=>x.Id).Skip((n-1)*size).Take(size).ToListAsync(),total=await q.CountAsync()});
        });
        routes.MapGet("/{id:guid}",async(Guid id,HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var s=await scopes.Require(http,permission:"vehicles.read");var v=await db.Set<Vehicle>().AsNoTracking().SingleOrDefaultAsync(x=>x.CompanyId==s.User.CompanyId&&x.Id==id);return v is null?Results.NotFound():Results.Ok(v);
        });
        routes.MapPost("",async(VehicleInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var s=await scopes.Require(http,permission:"vehicles.write");
            string? Clean(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim().ToUpperInvariant();
            var vin=Clean(input.Vin);var plate=Clean(input.Plate);var province=Clean(input.Province);
            if((vin is null&&plate is null)||(vin is not null&&(vin.Length!=17||!vin.All(char.IsAsciiLetterOrDigit)))||(plate is null)!=(province is null)||(plate?.Length??0)>20||(province?.Length??0)>80)return ApiError.Result(400,"VEHICLE_IDENTITY_INVALID");
            await CustomerName(db,s.User.CompanyId,input.CustomerId);
            var model=await db.Set<VehicleModel>().SingleOrDefaultAsync(x=>x.Id==input.ModelId&&x.CompanyId==s.User.CompanyId&&!x.Archived);
            var brand=model is null?null:await db.Set<VehicleBrand>().SingleOrDefaultAsync(x=>x.Id==model.BrandId&&x.CompanyId==s.User.CompanyId&&!x.Archived);
            if(brand is null||model is null||!await db.Set<VehicleType>().AnyAsync(x=>x.Id==input.TypeId&&x.CompanyId==s.User.CompanyId&&!x.Archived)||!await db.Set<EnergyType>().AnyAsync(x=>x.Id==input.EnergyId&&x.CompanyId==s.User.CompanyId&&!x.Archived))return ApiError.Result(400,"REFERENCE_UNAVAILABLE");
            if(await db.Set<Vehicle>().AnyAsync(x=>x.CompanyId==s.User.CompanyId&&((vin!=null&&x.Vin==vin)||(plate!=null&&x.Plate==plate&&x.Province==province))))return ApiError.Result(409,"VEHICLE_DUPLICATE");
            var v=new Vehicle{CompanyId=s.User.CompanyId,CustomerId=input.CustomerId,ModelId=input.ModelId,TypeId=input.TypeId,EnergyId=input.EnergyId,Vin=vin,Plate=plate,Province=province,Name=$"{brand.Name} {model.Name}",CreatedUtc=sessions.Now};
            db.Add(v);sessions.Audit(s.User,"Vehicle.Registered",v.Id.ToString());await db.SaveChangesAsync();await tx.CommitAsync();return Results.Created($"/api/crm/vehicles/{v.Id}",v);
        });
    }
}
