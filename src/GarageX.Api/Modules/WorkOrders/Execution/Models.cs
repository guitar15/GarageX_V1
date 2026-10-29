using System.Text.Json.Serialization;

namespace GarageX.Api.Modules.WorkOrders.Execution;

// Execution is separate from intake and is test-only until owner policies are confirmed.
public sealed class WorkExecution
{
    public Guid OrderId { get; set; }
    public string State { get; set; } = "PendingApproval";
    public string ResumeState { get; set; } = "";
    public Guid EstimateId { get; set; }
    public Guid SubmittedBy { get; set; }
    public Guid? ApprovedBy { get; set; }
    public string PolicyReference { get; set; } = "";
    public DateTime EffectiveFromUtc { get; set; }
    public DateTime EffectiveToUtc { get; set; }
    public string Checklist { get; set; } = "";
    public int WarrantyDays { get; set; }
    public decimal WarrantyDistance { get; set; }
    public string WarrantyTerms { get; set; } = "";
    public decimal HourlyCost { get; set; }
    public Guid? SourceOrderId { get; set; }
    public string Recipient { get; set; } = "";
    public string DeliveryEvidence { get; set; } = "";
    public string ClearanceReference { get; set; } = "";
    public string ClearanceKind { get; set; } = "";
    public decimal Outstanding { get; set; }
    public DateTime? DueUtc { get; set; }
    public DateTime? DeliveredUtc { get; set; }
    public decimal? DeliveryOdometer { get; set; }
    public decimal? ReviewedCost { get; set; }
}
public sealed class ExecutionTask
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid EstimateLineId { get; set; }
    public string Name { get; set; } = "";
    public int Revision { get; set; } = 1;
    public string Result { get; set; } = "";
    public bool Complete { get; set; }
}
public sealed class TechnicianAssignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = "";
    public bool Primary { get; set; }
    public bool Active { get; set; } = true;
    public DateTime FromUtc { get; set; }
    public DateTime ToUtc { get; set; }
    public DateTime? AcceptedUtc { get; set; }
    public string QualificationEvidence { get; set; } = "";
}
public sealed class WorkInterval
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssignmentId { get; set; }
    public Guid UserId { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime? EndUtc { get; set; }
    public string StopReason { get; set; } = "";
    public decimal HourlyCost { get; set; }
}
public sealed class QualityAttempt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public int Revision { get; set; }
    public Guid InspectorId { get; set; }
    public DateTime OccurredUtc { get; set; }
    public bool Passed { get; set; }
    public bool SafetyDefect { get; set; }
    public string Checklist { get; set; } = "";
    public string Evidence { get; set; } = "";
    public Guid? ResponsibleUserId { get; set; }
}
public sealed class ExecutionPart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public Guid RequestId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Approved { get; set; }
    public decimal Reserved { get; set; }
    public bool Cancelled { get; set; }
}
public sealed class QualityCheckResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AttemptId { get; set; }
    public int Position { get; set; }
    public string Label { get; set; } = "";
    public bool Passed { get; set; }
    public string Evidence { get; set; } = "";
}
public sealed record QualityCheckInput(string Label,bool Passed,string Evidence);
public sealed class ExecutionEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid RequestId { get; set; }
    public int Version { get; set; }
    public string Action { get; set; } = "";
    public string BeforeState { get; set; } = "";
    public string AfterState { get; set; } = "";
    public Guid ActorId { get; set; }
    public DateTime OccurredUtc { get; set; }
    public string Reason { get; set; } = "";
    [JsonIgnore] public string Hash { get; set; } = "";
    public Guid? ResultId { get; set; }
}
public sealed record ExecutionCommand(Guid RequestId, int Version, string Action, string Reason,
    Guid? TargetId = null, Guid? RelatedId = null, Guid? EmployeeId = null,
    decimal Quantity = 0, decimal Amount = 0, bool Flag = false,
    DateTimeOffset? From = null, DateTimeOffset? To = null, string Evidence = "",
    string PolicyReference = "", string Checklist = "", int WarrantyDays = 0,
    decimal WarrantyDistance = 0, string WarrantyTerms = "", decimal HourlyCost = 0,
    Guid? WarehouseId = null,QualityCheckInput[]? Checks = null);
