// File role: Supplier and purchasing reference drafts.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Purchasing;

public sealed class SupplierTerm : DraftRecord
{
    public int DueDays { get; set; }
    public string Currency { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record SupplierTermInput(string Code, string Name, int Version, int DueDays, string Currency, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public sealed class Supplier : DraftRecord
{
    public string PartyType { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public Guid TermId { get; set; }
}
public sealed record SupplierInput(string Code, string Name, int Version, string PartyType, string ContactName, string Phone, string Email, string Address, Guid TermId) : IDraftInput;

public static class PurchasingMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<SupplierTerm>("PurchasingSupplierTermDrafts", true);
        model.Entity<SupplierTerm>().Property(x=>x.Currency).HasMaxLength(32);
        model.ConfigureDraft<Supplier>("PurchasingSupplierDrafts", true);
        model.Entity<Supplier>().Property(x=>x.PartyType).HasMaxLength(32);
        model.Entity<Supplier>().Property(x=>x.ContactName).HasMaxLength(160);
        model.Entity<Supplier>().Property(x=>x.Phone).HasMaxLength(32);
        model.Entity<Supplier>().Property(x=>x.Email).HasMaxLength(254);
        model.Entity<Supplier>().Property(x=>x.Address).HasMaxLength(500);
        model.Entity<GarageX.Api.Modules.Purchasing.SupplierTerm>().HasAlternateKey("CompanyId","Id");
        model.Entity<Supplier>().HasOne<GarageX.Api.Modules.Purchasing.SupplierTerm>().WithMany().HasForeignKey("CompanyId","TermId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<SupplierTerm,SupplierTermInput>("/api/purchasing/masters/supplierTerms",true,
            i=> (i.DueDays >= 0 && i.DueDays <= 3650) && (i.Currency is "THB" or "USD" or "EUR") && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.DueDays=i.DueDays;e.Currency=i.Currency.Trim();e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<GarageX.Api.Modules.Purchasing.Supplier>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.TermId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"supplierTerms");
        app.MapDraftEndpoints<Supplier,SupplierInput>("/api/purchasing/masters/suppliers",true,
            i=> (i.PartyType is "Individual" or "Organization") && (i.ContactName is not null && i.ContactName.Length <= 160) && (i.Phone is not null && i.Phone.Length <= 32) && (i.Email is not null && i.Email.Length <= 254) && (i.Address is not null && i.Address.Length <= 500) && (i.TermId != Guid.Empty) && (MasterValidation.Phone(i.Phone) && MasterValidation.Email(i.Email)),
            (e,i)=>{e.PartyType=i.PartyType.Trim();e.ContactName=i.ContactName.Trim();e.Phone=i.Phone.Trim();e.Email=i.Email.Trim();e.Address=i.Address.Trim();e.TermId=i.TermId;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Purchasing.SupplierTerm>().AnyAsync(x=>x.Id==i.TermId && x.CompanyId==scope.User.CompanyId && !x.Archived),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:true,permission:"suppliers");
    }
}
