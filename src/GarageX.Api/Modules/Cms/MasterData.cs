// File role: Content and promotion drafts; no public publication or POS redemption.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Cms;

public sealed class ContentEntry : DraftRecord
{
    public string ContentKind { get; set; } = "";
    public string Body { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string LinkUrl { get; set; } = "";
    public int DisplayOrder { get; set; }
    public string Channel { get; set; } = "";
}
public sealed record ContentEntryInput(string Code, string Name, int Version, string ContentKind, string Body, string ImageUrl, string LinkUrl, int DisplayOrder, string Channel) : IDraftInput;

public sealed class PromotionDraft : DraftRecord, IBranchDraft
{
    public Guid BranchId { get; set; }
    public string PromotionType { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Value { get; set; }
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal MinimumSpend { get; set; }
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal DiscountCap { get; set; }
    public int TotalQuota { get; set; }
    public int MemberQuota { get; set; }
    public string Channel { get; set; } = "";
    public string EligibleKind { get; set; } = "";
    public Guid? ItemId { get; set; }
    public Guid? ServiceId { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime EffectiveTo { get; set; }
    public string Body { get; set; } = "";
}
public sealed record PromotionDraftInput(string Code, string Name, int Version, string PromotionType, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Value, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal MinimumSpend, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal DiscountCap, int TotalQuota, int MemberQuota, string Channel, string EligibleKind, Guid? ItemId, Guid? ServiceId, DateTime EffectiveFrom, DateTime EffectiveTo, string Body) : IDraftInput;

public static class CmsMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<ContentEntry>("CmsContentEntryDrafts", true);
        model.Entity<ContentEntry>().Property(x=>x.ContentKind).HasMaxLength(32);
        model.Entity<ContentEntry>().Property(x=>x.Body).HasMaxLength(4000);
        model.Entity<ContentEntry>().Property(x=>x.ImageUrl).HasMaxLength(500);
        model.Entity<ContentEntry>().Property(x=>x.LinkUrl).HasMaxLength(500);
        model.Entity<ContentEntry>().Property(x=>x.Channel).HasMaxLength(32);
        model.ConfigureDraft<PromotionDraft>("CmsPromotionDraftDrafts", false);
        model.Entity<PromotionDraft>().Property(x=>x.PromotionType).HasMaxLength(32);
        model.Entity<PromotionDraft>().Property(x=>x.Value).HasPrecision(18,4);
        model.Entity<PromotionDraft>().Property(x=>x.MinimumSpend).HasPrecision(18,4);
        model.Entity<PromotionDraft>().Property(x=>x.DiscountCap).HasPrecision(18,4);
        model.Entity<PromotionDraft>().Property(x=>x.Channel).HasMaxLength(32);
        model.Entity<PromotionDraft>().Property(x=>x.EligibleKind).HasMaxLength(32);
        model.Entity<GarageX.Api.Modules.Inventory.Item>().HasAlternateKey("CompanyId","Id");
        model.Entity<PromotionDraft>().HasOne<GarageX.Api.Modules.Inventory.Item>().WithMany().HasForeignKey("CompanyId","ItemId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<GarageX.Api.Modules.Service.ServiceDefinition>().HasAlternateKey("CompanyId","Id");
        model.Entity<PromotionDraft>().HasOne<GarageX.Api.Modules.Service.ServiceDefinition>().WithMany().HasForeignKey("CompanyId","ServiceId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<PromotionDraft>().Property(x=>x.Body).HasMaxLength(2000);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<ContentEntry,ContentEntryInput>("/api/cms/masters/content",true,
            i=> (i.ContentKind is "Shop" or "Banner" or "Service") && (i.Body is not null && i.Body.Length <= 4000 && !string.IsNullOrWhiteSpace(i.Body)) && (i.ImageUrl is not null && i.ImageUrl.Length <= 500) && (i.LinkUrl is not null && i.LinkUrl.Length <= 500) && (i.DisplayOrder >= 0 && i.DisplayOrder <= 10000) && (i.Channel is "Website" or "Display") && (MasterValidation.SafeUrl(i.ImageUrl) && MasterValidation.SafeUrl(i.LinkUrl)),
            (e,i)=>{e.ContentKind=i.ContentKind.Trim();e.Body=i.Body.Trim();e.ImageUrl=i.ImageUrl.Trim();e.LinkUrl=i.LinkUrl.Trim();e.DisplayOrder=i.DisplayOrder;e.Channel=i.Channel.Trim();},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"content");
        app.MapDraftEndpoints<PromotionDraft,PromotionDraftInput>("/api/cms/masters/promotions",false,
            i=> (i.PromotionType is "Publicity" or "Amount" or "Percent" or "SpecialPrice") && (i.Value >= 0 && i.Value <= 99999999999999.9999m && decimal.Round(i.Value,4)==i.Value) && (i.MinimumSpend >= 0 && i.MinimumSpend <= 99999999999999.9999m && decimal.Round(i.MinimumSpend,4)==i.MinimumSpend) && (i.DiscountCap >= 0 && i.DiscountCap <= 99999999999999.9999m && decimal.Round(i.DiscountCap,4)==i.DiscountCap) && (i.TotalQuota >= 0 && i.TotalQuota <= 1000000) && (i.MemberQuota >= 0 && i.MemberQuota <= 1000000) && (i.Channel is "Website" or "Display" or "POS") && (i.EligibleKind is "Bill" or "Item" or "Service") && (true) && (true) && (i.EffectiveFrom.Kind == DateTimeKind.Utc && i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Kind == DateTimeKind.Utc && i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.Body is not null && i.Body.Length <= 2000 && !string.IsNullOrWhiteSpace(i.Body)) && (i.EffectiveTo > i.EffectiveFrom && (i.PromotionType == "Publicity" ? i.Value == 0 : i.Value > 0) && (i.PromotionType != "Percent" || i.Value <= 100) && (i.EligibleKind == "Bill" ? i.ItemId == null && i.ServiceId == null : i.EligibleKind == "Item" ? i.ItemId != null && i.ServiceId == null : i.ServiceId != null && i.ItemId == null)),
            (e,i)=>{e.PromotionType=i.PromotionType.Trim();e.Value=i.Value;e.MinimumSpend=i.MinimumSpend;e.DiscountCap=i.DiscountCap;e.TotalQuota=i.TotalQuota;e.MemberQuota=i.MemberQuota;e.Channel=i.Channel.Trim();e.EligibleKind=i.EligibleKind.Trim();e.ItemId=i.ItemId;e.ServiceId=i.ServiceId;e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;e.Body=i.Body.Trim();},
            validateReferences:async(db,scope,i)=>(i.ItemId == null || await db.Set<GarageX.Api.Modules.Inventory.Item>().AnyAsync(x=>x.Id==i.ItemId && x.CompanyId==scope.User.CompanyId && !x.Archived)) && (i.ServiceId == null || await db.Set<GarageX.Api.Modules.Service.ServiceDefinition>().AnyAsync(x=>x.Id==i.ServiceId && x.CompanyId==scope.User.CompanyId && x.Enabled)),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"promotions");
    }
}
