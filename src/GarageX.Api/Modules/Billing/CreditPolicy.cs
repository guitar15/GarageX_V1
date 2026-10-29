// File role: Credit-policy draft schema and scoped CRUD.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Billing;
public sealed class CreditPolicy : DraftRecord, IBranchDraft { public Guid BranchId { get; set; } [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal LimitAmount { get; set; } public int TermDays { get; set; } public string Currency { get; set; } = ""; }
public sealed record CreditInput(string Code, string Name, int Version, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal LimitAmount, int TermDays, string Currency) : IDraftInput;
public static class BillingModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model) { model.ConfigureDraft<CreditPolicy>("BillingCreditDrafts"); model.Entity<CreditPolicy>().Property(x => x.LimitAmount).HasPrecision(18, 4); model.Entity<CreditPolicy>().Property(x => x.Currency).HasMaxLength(3); }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app) => app.MapDraftEndpoints<CreditPolicy, CreditInput>("/api/billing/credit-policies", false,
        input => input.LimitAmount is >= 0 and < 100000000000000m && decimal.Round(input.LimitAmount, 4) == input.LimitAmount && input.TermDays is >= 0 and <= 3650 && DraftEndpoints.ValidCurrency(input.Currency),
        (entity, input) => { entity.LimitAmount = input.LimitAmount; entity.TermDays = input.TermDays; entity.Currency = input.Currency; });
}