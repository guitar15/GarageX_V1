// File role: Read-only service-price simulation and readiness blockers.
using System.Globalization;
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Service;

public sealed record ServiceSimulationInput(Guid? PriceId, int Version,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Quantity, string? At);

public static class ServicePriceSimulation
{
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app) => app.MapPost("/api/service/catalog/{id:guid}/prices/simulate",
        async (Guid id, ServiceSimulationInput input, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, permission: "services.read");
            await using var transaction = await db.Database.BeginTransactionAsync();
            var service = await db.Set<ServiceDefinition>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId);
            if (service is null) return Results.NotFound();
            if (service.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
            var prices = db.Set<ServicePriceDraft>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.ServiceId == id);
            var price = input.PriceId is null ? null : await prices.SingleOrDefaultAsync(x => x.Id == input.PriceId);
            if (input.PriceId.HasValue && price is null) return Results.NotFound();
            var issues = new List<string>();
            if (!service.Enabled) issues.Add("SERVICE_DISABLED");
            if (price is null) issues.Add("SIM_PRICE_REQUIRED");
            var validQuantity = input.Quantity is > 0 and <= 1000000m && decimal.Round(input.Quantity.Value, 4) == input.Quantity.Value;
            if (!validQuantity) issues.Add("SIM_QUANTITY_REQUIRED");
            var validTime = ServiceCatalog.TryTime(input.At, out var at);
            if (!validTime) issues.Add("SIM_TIME_REQUIRED");
            if (price is not null)
            {
                if (price.UnitCode != service.UnitCode) issues.Add("SIM_UNIT_CHANGED");
                if (validTime && (at.UtcDateTime < price.EffectiveFromUtc || price.EffectiveToUtc.HasValue && at.UtcDateTime >= price.EffectiveToUtc.Value)) issues.Add("SIM_OUTSIDE_PERIOD");
                var overlapping = prices.Where(x => x.Id != price.Id && x.Currency == price.Currency && x.UnitCode == price.UnitCode
                    && (!x.EffectiveToUtc.HasValue || x.EffectiveToUtc.Value > price.EffectiveFromUtc));
                if (price.EffectiveToUtc is { } until) overlapping = overlapping.Where(x => x.EffectiveFromUtc < until);
                if (await overlapping.AnyAsync()) issues.Add("SIM_OVERLAP");
            }
            // No authority or financial policy has been configured; arithmetic is not permission to submit.
            string[] missingPolicy = ["SIM_SCOPE_PENDING", "SIM_PRICE_APPROVAL_PENDING", "SIM_TAX_PENDING", "SIM_ROUNDING_PENDING", "SIM_EVENT_PENDING", "SIM_AUTHORITY_PENDING", "SIM_WORKFLOW_PENDING"];
            var amount = price is not null && validQuantity && service.Enabled && price.UnitCode == service.UnitCode
                ? (price.Amount * input.Quantity!.Value).ToString("0.############################", CultureInfo.InvariantCulture) : null;
            return Results.Ok(new {
                serviceId = id, serviceCode = service.Code, serviceName = service.Name, serviceVersion = service.Version,
                companyId = scope.User.CompanyId, branchId = scope.BranchId,
                priceId = price?.Id, revision = price?.Revision, unitCode = price?.UnitCode,
                unitPrice = price?.Amount.ToString(CultureInfo.InvariantCulture), currency = price?.Currency,
                effectiveFromUtc = price?.EffectiveFromUtc, effectiveToUtc = price?.EffectiveToUtc,
                quantity = input.Quantity?.ToString(CultureInfo.InvariantCulture), atUtc = validTime ? (DateTime?)at.UtcDateTime : null,
                unroundedAmount = amount, issues, missingPolicy, canSubmit = false
            });
        }).RequireAuthorization();
}
