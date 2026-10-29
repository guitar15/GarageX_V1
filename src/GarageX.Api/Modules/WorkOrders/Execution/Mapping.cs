using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Inventory;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders.Execution;
public static class ExecutionMapping
{
    public static void Configure(ModelBuilder model)
    {
        var e=model.Entity<WorkExecution>();e.ToTable("WorkOrderTrialExecutions");e.HasKey(x=>x.OrderId);
        e.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<EstimateDraft>().WithMany().HasForeignKey(x=>x.EstimateId).OnDelete(DeleteBehavior.Restrict);
        e.Property(x=>x.State).HasMaxLength(32);e.Property(x=>x.ResumeState).HasMaxLength(32);
        e.Property(x=>x.PolicyReference).HasMaxLength(160);e.Property(x=>x.Checklist).HasMaxLength(2000);e.Property(x=>x.WarrantyTerms).HasMaxLength(2000);
        e.Property(x=>x.Recipient).HasMaxLength(160);e.Property(x=>x.DeliveryEvidence).HasMaxLength(2000);e.Property(x=>x.ClearanceReference).HasMaxLength(2000);e.Property(x=>x.ClearanceKind).HasMaxLength(32);
        e.Property(x=>x.WarrantyDistance).HasPrecision(12,1);e.Property(x=>x.DeliveryOdometer).HasPrecision(12,1);
        e.Property(x=>x.HourlyCost).HasPrecision(18,4);e.Property(x=>x.Outstanding).HasPrecision(18,4);e.Property(x=>x.ReviewedCost).HasPrecision(24,8);
        var t=model.Entity<ExecutionTask>();t.ToTable("WorkOrderTrialTasks");t.HasKey(x=>x.Id);
        t.HasOne<WorkExecution>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);
        t.HasOne<EstimateDraftLine>().WithMany().HasForeignKey(x=>x.EstimateLineId).OnDelete(DeleteBehavior.Restrict);
        t.HasIndex(x=>new{x.OrderId,x.EstimateLineId}).IsUnique();t.Property(x=>x.Name).HasMaxLength(160);t.Property(x=>x.Result).HasMaxLength(2000);
        var a=model.Entity<TechnicianAssignment>();a.ToTable("WorkOrderTrialAssignments");a.HasKey(x=>x.Id);
        a.HasOne<ExecutionTask>().WithMany().HasForeignKey(x=>x.TaskId).OnDelete(DeleteBehavior.Restrict);
        a.HasOne<Modules.Hr.Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        a.Property(x=>x.Name).HasMaxLength(160);a.Property(x=>x.QualificationEvidence).HasMaxLength(2000);a.HasIndex(x=>new{x.UserId,x.Active,x.FromUtc,x.ToUtc});
        var w=model.Entity<WorkInterval>();w.ToTable("WorkOrderTrialIntervals");w.HasKey(x=>x.Id);w.HasOne<TechnicianAssignment>().WithMany().HasForeignKey(x=>x.AssignmentId).OnDelete(DeleteBehavior.Restrict);w.HasIndex(x=>new{x.UserId,x.EndUtc});w.Property(x=>x.StopReason).HasMaxLength(1000);w.Property(x=>x.HourlyCost).HasPrecision(18,4);
        var q=model.Entity<QualityAttempt>();q.ToTable("WorkOrderTrialQuality");q.HasKey(x=>x.Id);q.HasOne<ExecutionTask>().WithMany().HasForeignKey(x=>x.TaskId).OnDelete(DeleteBehavior.Restrict);q.HasIndex(x=>new{x.TaskId,x.Revision,x.OccurredUtc});q.Property(x=>x.Checklist).HasMaxLength(2000);q.Property(x=>x.Evidence).HasMaxLength(2000);
        var p=model.Entity<ExecutionPart>();p.ToTable("WorkOrderTrialParts");p.HasKey(x=>x.Id);p.HasOne<ExecutionTask>().WithMany().HasForeignKey(x=>x.TaskId).OnDelete(DeleteBehavior.Restrict);p.HasOne<WorkOrderPartsRequest>().WithMany().HasForeignKey(x=>x.RequestId).OnDelete(DeleteBehavior.Restrict);p.HasIndex(x=>x.RequestId).IsUnique();p.HasOne<Warehouse>().WithMany().HasForeignKey(x=>x.WarehouseId).OnDelete(DeleteBehavior.Restrict);p.Property(x=>x.Approved).HasPrecision(18,4);p.Property(x=>x.Reserved).HasPrecision(18,4);
        var h=model.Entity<ExecutionEvent>();h.ToTable("WorkOrderTrialEvents");h.HasKey(x=>x.Id);h.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);h.HasIndex(x=>new{x.OrderId,x.RequestId}).IsUnique();h.HasIndex(x=>new{x.OrderId,x.Version}).IsUnique();h.Property(x=>x.Action).HasMaxLength(32);h.Property(x=>x.BeforeState).HasMaxLength(32);h.Property(x=>x.AfterState).HasMaxLength(32);h.Property(x=>x.Reason).HasMaxLength(1000);h.Property(x=>x.Hash).HasMaxLength(64);
        var c=model.Entity<WarrantyCase>();c.ToTable("WorkOrderTrialWarrantyCases");c.HasKey(x=>x.Id);c.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.SourceOrderId).OnDelete(DeleteBehavior.Restrict);c.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.NewOrderId).OnDelete(DeleteBehavior.Restrict);c.HasIndex(x=>x.NewOrderId).IsUnique();c.HasOne<ExecutionTask>().WithMany().HasForeignKey(x=>x.SourceTaskId).OnDelete(DeleteBehavior.Restrict);c.Property(x=>x.Terms).HasMaxLength(2000);c.Property(x=>x.Diagnosis).HasMaxLength(2000);c.Property(x=>x.CostBearer).HasMaxLength(32);
        WorkOrderTrialInventory.Configure(model);
        var check=model.Entity<QualityCheckResult>();check.ToTable("WorkOrderTrialQualityChecks");check.HasKey(x=>x.Id);check.HasOne<QualityAttempt>().WithMany().HasForeignKey(x=>x.AttemptId).OnDelete(DeleteBehavior.Restrict);check.HasIndex(x=>new{x.AttemptId,x.Position}).IsUnique();check.Property(x=>x.Label).HasMaxLength(2000);check.Property(x=>x.Evidence).HasMaxLength(1000);
        model.Entity<WorkOrderTrialMovement>().HasOne<ExecutionPart>().WithMany().HasForeignKey(x=>x.PartId).OnDelete(DeleteBehavior.Restrict);
    }
}
public sealed class WarrantyCase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceOrderId { get; set; }
    public Guid SourceTaskId { get; set; }
    public Guid NewOrderId { get; set; }
    public string Terms { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string CostBearer { get; set; } = "";
    public DateTime OpenedUtc { get; set; }
}

