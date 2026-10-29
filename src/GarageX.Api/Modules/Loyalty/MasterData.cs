// File role: Loyalty reference drafts without live points posting.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Loyalty;

public sealed class MemberTier : DraftRecord
{
    public string Qualification { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Threshold { get; set; }
    public int WindowDays { get; set; }
    public string Benefits { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record MemberTierInput(string Code, string Name, int Version, string Qualification, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Threshold, int WindowDays, string Benefits, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public static class LoyaltyMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<MemberTier>("LoyaltyMemberTierDrafts", true);
        model.Entity<MemberTier>().Property(x=>x.Qualification).HasMaxLength(32);
        model.Entity<MemberTier>().Property(x=>x.Threshold).HasPrecision(18,4);
        model.Entity<MemberTier>().Property(x=>x.Benefits).HasMaxLength(500);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<MemberTier,MemberTierInput>("/api/loyalty/masters/tiers",true,
            i=> (i.Qualification is "Spend" or "Points" or "Visits") && (i.Threshold >= 0 && i.Threshold <= 99999999999999.9999m && decimal.Round(i.Threshold,4)==i.Threshold) && (i.WindowDays >= 0 && i.WindowDays <= 3650) && (i.Benefits is not null && i.Benefits.Length <= 500 && !string.IsNullOrWhiteSpace(i.Benefits)) && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.WindowDays > 0 && i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.Qualification=i.Qualification.Trim();e.Threshold=i.Threshold;e.WindowDays=i.WindowDays;e.Benefits=i.Benefits.Trim();e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"tiers");
    }
}
