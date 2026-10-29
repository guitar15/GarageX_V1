// File role: Accounting reference drafts, not journal posting.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Accounting;

public sealed class AccountingPeriod : DraftRecord
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
public sealed record AccountingPeriodInput(string Code, string Name, int Version, DateOnly StartDate, DateOnly EndDate) : IDraftInput;

public sealed class AccountMapping : DraftRecord
{
    public string SourceEvent { get; set; } = "";
    public Guid DebitAccountId { get; set; }
    public Guid CreditAccountId { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record AccountMappingInput(string Code, string Name, int Version, string SourceEvent, Guid DebitAccountId, Guid CreditAccountId, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public static class AccountingMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<AccountingPeriod>("AccountingAccountingPeriodDrafts", true);
        model.ConfigureDraft<AccountMapping>("AccountingAccountMappingDrafts", true);
        model.Entity<AccountMapping>().Property(x=>x.SourceEvent).HasMaxLength(32);
        model.Entity<GarageX.Api.Modules.Accounting.Account>().HasAlternateKey("CompanyId","Id");
        model.Entity<AccountMapping>().HasOne<GarageX.Api.Modules.Accounting.Account>().WithMany().HasForeignKey("CompanyId","DebitAccountId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<GarageX.Api.Modules.Accounting.Account>().HasAlternateKey("CompanyId","Id");
        model.Entity<AccountMapping>().HasOne<GarageX.Api.Modules.Accounting.Account>().WithMany().HasForeignKey("CompanyId","CreditAccountId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<AccountingPeriod,AccountingPeriodInput>("/api/accounting/masters/periods",true,
            i=> (i.StartDate.Year >= 2000 && i.StartDate.Year <= 2200) && (i.EndDate.Year >= 2000 && i.EndDate.Year <= 2200) && (i.EndDate > i.StartDate),
            (e,i)=>{e.StartDate=i.StartDate;e.EndDate=i.EndDate;},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"periods");
        app.MapDraftEndpoints<AccountMapping,AccountMappingInput>("/api/accounting/masters/accountMappings",true,
            i=> (i.SourceEvent is "ServiceSale" or "PartSale" or "PaymentReceipt" or "SupplierInvoice" or "InventoryCost") && (i.DebitAccountId != Guid.Empty) && (i.CreditAccountId != Guid.Empty) && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.DebitAccountId != i.CreditAccountId && i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.SourceEvent=i.SourceEvent.Trim();e.DebitAccountId=i.DebitAccountId;e.CreditAccountId=i.CreditAccountId;e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Accounting.Account>().AnyAsync(x=>x.Id==i.DebitAccountId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<GarageX.Api.Modules.Accounting.Account>().AnyAsync(x=>x.Id==i.CreditAccountId && x.CompanyId==scope.User.CompanyId && !x.Archived),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"accountMappings");
    }
}
