// File role: Read-only financial-flow readiness; transaction endpoints remain closed.
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.WorkOrders;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Billing;

// Read-only bridge: Billing sees accepted Work Order snapshots but cannot treat proposed prices as issued receivables.
public static class BillingReadiness
{
    // These are implementation gates, not policy decisions or transaction states.
    private static readonly object[] FlowStages =
    [
        new { code = "INVOICE", owner = "Billing", blockers = new[] { "COMMERCIAL_POLICY_NOT_PUBLISHED", "TAX_POLICY_NOT_PUBLISHED", "APPROVAL_AUTHORITY_UNCONFIRMED", "INVOICE_ISSUANCE_NOT_IMPLEMENTED" } },
        new { code = "PAYMENT", owner = "Billing", blockers = new[] { "PAYMENT_CONFIRMATION_NOT_IMPLEMENTED", "PAYMENT_IDEMPOTENCY_NOT_IMPLEMENTED" } },
        new { code = "ALLOCATION_REFUND", owner = "Billing", blockers = new[] { "ALLOCATION_LEDGER_NOT_IMPLEMENTED", "REFUND_RESERVATION_NOT_IMPLEMENTED" } },
        new { code = "TAX_DOCUMENT", owner = "Tax", blockers = new[] { "TAX_POINT_RULE_NOT_CONFIRMED", "TAX_DOCUMENT_NOT_IMPLEMENTED" } },
        new { code = "POSTING_RECONCILIATION", owner = "Accounting", blockers = new[] { "POSTING_MAPPING_NOT_CONFIRMED", "JOURNAL_RECONCILIATION_NOT_IMPLEMENTED" } },
        new { code = "POS_FULFILLMENT", owner = "POS", blockers = new[] { "STOCK_ISSUE_NOT_IMPLEMENTED", "POS_PAYMENT_RECOVERY_NOT_IMPLEMENTED" } }
    ];

    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/billing/readiness", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize) =>
        {
            var scope = await scopes.Require(http, permission: "billing.read");
            var number = page ?? 1; var size = pageSize ?? 20;
            if (number is < 1 or > 100000 || size is < 1 or > 100) return ApiError.Result(400, "VALIDATION_FAILED");
            var orders = await db.Set<RepairOrder>().AsNoTracking()
                .Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId)
                .OrderByDescending(x => x.CreatedUtc).Take(500).ToArrayAsync();
            var orderIds = orders.Select(x => x.Id).ToArray();
            var estimates = await db.Set<EstimateDraft>().AsNoTracking().Where(x => orderIds.Contains(x.OrderId)).ToArrayAsync();
            var latest = estimates.GroupBy(x => x.OrderId).Select(g => g.OrderByDescending(x => x.Revision).First()).ToArray();
            var estimateIds = latest.Select(x => x.Id).ToArray();
            var evidence = await db.Set<CustomerAcceptanceEvidence>().AsNoTracking().Where(x => estimateIds.Contains(x.EstimateId)).ToArrayAsync();
            var acceptedEstimateIds = evidence.Select(x => x.EstimateId).ToArray();
            var lines = await db.Set<EstimateDraftLine>().AsNoTracking().Where(x => acceptedEstimateIds.Contains(x.EstimateId)).ToArrayAsync();
            var acceptedByEstimate = evidence.ToDictionary(x => x.EstimateId, x => JsonSerializer.Deserialize<Guid[]>(x.SelectedLineIds) ?? []);
            var candidates = latest.Where(x => acceptedByEstimate.ContainsKey(x.Id)).Select(estimate =>
            {
                var order = orders.Single(x => x.Id == estimate.OrderId);
                var selected = acceptedByEstimate[estimate.Id].ToHashSet();
                var acceptedLines = lines.Where(x => x.EstimateId == estimate.Id && selected.Contains(x.Id)).ToArray();
                var hasUnpriced = acceptedLines.Any(x => x.ProposedUnitPrice is null);
                var proposedTotal = hasUnpriced ? (decimal?)null : acceptedLines.Sum(x => x.Quantity * x.ProposedUnitPrice!.Value);
                return new
                {
                    workOrderId = order.Id, workOrderCode = order.Code, customerName = order.CustomerName,
                    estimateId = estimate.Id, estimateRevision = estimate.Revision, estimate.Currency,
                    acceptedLineCount = acceptedLines.Length,
                    proposedNetAmount = proposedTotal?.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture),
                    amountStatus = hasUnpriced ? "Incomplete" : "Proposed",
                    canIssue = false,
                    blockers = new[] { "COMMERCIAL_POLICY_NOT_PUBLISHED", "TAX_POLICY_NOT_PUBLISHED", "APPROVAL_AUTHORITY_UNCONFIRMED" }
                };
            }).OrderByDescending(x => x.workOrderCode).ToArray();
            return Results.Ok(new { items = candidates.Skip((number - 1) * size).Take(size), total = candidates.Length, page = number, pageSize = size,
                flow = FlowStages,
                policies = new { commercial = "Pending", tax = "Pending", approvers = "Pending" } });
        }).RequireAuthorization();
    }
}
