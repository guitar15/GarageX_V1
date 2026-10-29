// File role: Tax-policy draft schema; rates are not active transaction rules.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Tax;
public sealed class TaxPolicy : DraftRecord, IBranchDraft { public Guid BranchId { get; set; } [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Rate { get; set; } public string Reference { get; set; } = ""; }
public sealed record TaxInput(string Code, string Name, int Version, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Rate, string Reference) : IDraftInput;
public static class TaxModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model) { model.ConfigureDraft<TaxPolicy>("TaxPolicyDrafts"); model.Entity<TaxPolicy>().Property(x => x.Rate).HasPrecision(7, 4); model.Entity<TaxPolicy>().Property(x => x.Reference).HasMaxLength(500); }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app) => app.MapDraftEndpoints<TaxPolicy, TaxInput>("/api/tax/policies", false,
        input => input.Rate is >= 0 and <= 100 && decimal.Round(input.Rate, 4) == input.Rate && !string.IsNullOrWhiteSpace(input.Reference) && input.Reference.Length <= 500,
        (entity, input) => { entity.Rate = input.Rate; entity.Reference = input.Reference.Trim(); });
}