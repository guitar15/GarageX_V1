// File role: Discount-policy draft schema; no live redemption.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Pricing;
public sealed class DiscountPolicy : DraftRecord, IBranchDraft { public Guid BranchId { get; set; } public string DiscountType { get; set; } = ""; [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Value { get; set; } public string Currency { get; set; } = ""; }
public sealed record DiscountInput(string Code, string Name, int Version, string DiscountType, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Value, string Currency) : IDraftInput;
public static class PricingModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model) { model.ConfigureDraft<DiscountPolicy>("PricingDiscountDrafts"); model.Entity<DiscountPolicy>().Property(x => x.DiscountType).HasMaxLength(16); model.Entity<DiscountPolicy>().Property(x => x.Value).HasPrecision(18, 4); model.Entity<DiscountPolicy>().Property(x => x.Currency).HasMaxLength(3); DiscountPolicySandbox.Configure(model); }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app) { DiscountPolicySandbox.Map(app); app.MapDraftEndpoints<DiscountPolicy, DiscountInput>("/api/pricing/discount-policies", false,
        input => input.DiscountType is "Amount" or "Percent" or "SpecialPrice" && input.Value is >= 0 and < 100000000000000m && decimal.Round(input.Value, 4) == input.Value && (input.DiscountType != "Percent" || input.Value <= 100) && DraftEndpoints.ValidCurrency(input.Currency),
        (entity, input) => { entity.DiscountType = input.DiscountType; entity.Value = input.Value; entity.Currency = input.Currency; }); }
}
