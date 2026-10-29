// File role: CRM draft catalogs for vehicle-related reference data.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Crm;

public sealed class VehicleBrand : DraftRecord
{
}
public sealed record VehicleBrandInput(string Code, string Name, int Version) : IDraftInput;

public sealed class VehicleModel : DraftRecord
{
    public Guid BrandId { get; set; }
}
public sealed record VehicleModelInput(string Code, string Name, int Version, Guid BrandId) : IDraftInput;

public sealed class CustomerContact : DraftRecord
{
    public Guid CustomerId { get; set; }
    public string Purpose { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
}
public sealed record CustomerContactInput(string Code, string Name, int Version, Guid CustomerId, string Purpose, string Phone, string Email, DateOnly ValidFrom, DateOnly ValidTo) : IDraftInput;

public static class CrmMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<VehicleBrand>("CrmVehicleBrandDrafts", true);
        model.ConfigureDraft<VehicleModel>("CrmVehicleModelDrafts", true);
        model.Entity<GarageX.Api.Modules.Crm.VehicleBrand>().HasAlternateKey("CompanyId","Id");
        model.Entity<VehicleModel>().HasOne<GarageX.Api.Modules.Crm.VehicleBrand>().WithMany().HasForeignKey("CompanyId","BrandId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.ConfigureDraft<CustomerContact>("CrmCustomerContactDrafts", true);
        model.Entity<GarageX.Api.Modules.Crm.Customer>().HasAlternateKey("CompanyId","Id");
        model.Entity<CustomerContact>().HasOne<GarageX.Api.Modules.Crm.Customer>().WithMany().HasForeignKey("CompanyId","CustomerId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<CustomerContact>().Property(x=>x.Purpose).HasMaxLength(160);
        model.Entity<CustomerContact>().Property(x=>x.Phone).HasMaxLength(32);
        model.Entity<CustomerContact>().Property(x=>x.Email).HasMaxLength(254);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<VehicleBrand,VehicleBrandInput>("/api/crm/masters/brands",true,
            i=> true,
            (e,i)=>{},
            validateReferences:null,
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<GarageX.Api.Modules.Crm.VehicleModel>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.BrandId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"brands");
        app.MapDraftEndpoints<VehicleModel,VehicleModelInput>("/api/crm/masters/vehicleModels",true,
            i=> (i.BrandId != Guid.Empty),
            (e,i)=>{e.BrandId=i.BrandId;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Crm.VehicleBrand>().AnyAsync(x=>x.Id==i.BrandId && x.CompanyId==scope.User.CompanyId && !x.Archived),
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<Vehicle>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.ModelId==e.Id), immutableCode:true,redactAudit:false,permission:"vehicleModels");
        app.MapDraftEndpoints<CustomerContact,CustomerContactInput>("/api/crm/masters/contacts",true,
            i=> (i.CustomerId != Guid.Empty) && (i.Purpose is not null && i.Purpose.Length <= 160 && !string.IsNullOrWhiteSpace(i.Purpose)) && (i.Phone is not null && i.Phone.Length <= 32) && (i.Email is not null && i.Email.Length <= 254) && (i.ValidFrom.Year >= 2000 && i.ValidFrom.Year <= 2200) && (i.ValidTo.Year >= 2000 && i.ValidTo.Year <= 2200) && (i.ValidTo >= i.ValidFrom && MasterValidation.Phone(i.Phone) && MasterValidation.Email(i.Email)),
            (e,i)=>{e.CustomerId=i.CustomerId;e.Purpose=i.Purpose.Trim();e.Phone=i.Phone.Trim();e.Email=i.Email.Trim();e.ValidFrom=i.ValidFrom;e.ValidTo=i.ValidTo;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Crm.Customer>().AnyAsync(x=>x.Id==i.CustomerId && x.CompanyId==scope.User.CompanyId && x.Active),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:true,permission:"contacts");
    }
}
