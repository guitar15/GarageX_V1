// File role: Read-only assessment of missing prerequisites for each work stage.
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using GarageX.Api.Infrastructure;

namespace GarageX.Api.Modules.WorkOrders;

public sealed record WorkRequirement(string Code, string Kind, string Owner);
public sealed record WorkStage(string Code, string Preparation, WorkRequirement[] Requirements);
public sealed record WorkReadinessResult(int OrderVersion, Guid? EstimateId, int? EstimateRevision, int? EstimateLineCount, int? EvidenceSelectedLineCount, WorkStage[] Stages);

// Readiness describes verified preparation and missing capabilities; it never authorizes a transition.
public static class WorkReadiness
{
    /// <summary>Read current records and derive a response without changing business state.</summary>
    public static async Task<WorkReadinessResult> Read(AppDbContext db, RepairOrder order)
    {
        var estimate = await db.Set<EstimateDraft>().AsNoTracking().Where(x => x.OrderId == order.Id)
            .OrderByDescending(x => x.Revision).FirstOrDefaultAsync();
        var quote = new List<WorkRequirement>();
        if (order.Status == "Draft") quote.Add(new("WO_RECEIVE_FIRST", "Data", "WorkOrders"));
        var lines = estimate is null ? [] : await db.Set<EstimateDraftLine>().AsNoTracking().Where(x => x.EstimateId == estimate.Id).ToArrayAsync();
        if (estimate is null) quote.Add(new("WO_ESTIMATE_MISSING", "Data", "WorkOrders"));
        else if (lines.Any(x => x.ProposedUnitPrice == null))
            quote.Add(new("WO_PRICE_MISSING", "Data", "WorkOrders"));
        quote.AddRange([new("WO_COMMERCIAL_POLICY", "Policy", "Service / Tax / Billing"),
            new("WO_PRICE_RESOLVER", "Implementation", "Service / Tax / Billing")]);
        var evidence = estimate is null ? null : await db.Set<CustomerAcceptanceEvidence>().AsNoTracking().SingleOrDefaultAsync(x => x.EstimateId == estimate.Id);
        var selectedCount = evidence is null ? (int?)null : (JsonSerializer.Deserialize<Guid[]>(evidence.SelectedLineIds)?.Length ?? 0);
        var acceptance = new List<WorkRequirement>();
        if (evidence is null) acceptance.Add(new("WO_EVIDENCE_MISSING", "Data", "WorkOrders"));
        else if (selectedCount < lines.Length) acceptance.Add(new("WO_PARTIAL_SCOPE_REVIEW", "Dependency", "WorkOrders"));
        acceptance.AddRange([new("WO_ACCEPTANCE_POLICY", "Policy", "WorkOrders / CRM"),
            new("WO_APPROVAL_SNAPSHOT", "Implementation", "WorkOrders")]);
        return new(order.Version, estimate?.Id, estimate?.Revision, estimate is null ? null : lines.Length, selectedCount,
        [
            new("Quote", estimate is null ? "NotRecorded" : "DraftRecorded", quote.ToArray()),
            new("Acceptance", evidence is not null ? "EvidenceRecorded" : "NotRecorded", acceptance.ToArray()),
            new("InternalApproval", "Unavailable", [new("WO_INTERNAL_APPROVAL_AUTHORITY", "Policy", "WorkOrders / Approvals"), new("WO_DEPOSIT_CREDIT_GATE", "Dependency", "Billing"), new("WO_START_AUTHORIZATION_ENGINE", "Implementation", "WorkOrders")]),
            new("Assignment", "Unavailable", [new("WO_AVAILABILITY_POLICY", "Policy", "HR"), new("WO_ASSIGNMENT_ENGINE", "Implementation", "WorkOrders / HR")]),
            new("ActualWork", "Unavailable", [new("WO_APPROVED_ASSIGNMENT", "Dependency", "WorkOrders"), new("WO_ACTUAL_LOGS", "Implementation", "WorkOrders")]),
            new("QC", "Unavailable", [new("WO_QC_POLICY", "Policy", "WorkOrders"), new("WO_QC_ENGINE", "Implementation", "WorkOrders")]),
            new("Handover", "Unavailable", [new("WO_HANDOVER_POLICY", "Policy", "WorkOrders / Billing"), new("WO_PAYMENT_CONTRACT", "Implementation", "Billing"), new("WO_HANDOVER_ENGINE", "Implementation", "WorkOrders")]),
            new("Closure", "Unavailable", [new("WO_RECONCILIATION", "Implementation", "Inventory / Billing"), new("WO_CLOSURE_ENGINE", "Implementation", "WorkOrders")]),
            new("Warranty", "Unavailable", [new("WO_WARRANTY_POLICY", "Policy", "WorkOrders"), new("WO_WARRANTY_ENGINE", "Implementation", "WorkOrders")])
        ]);
    }
}
