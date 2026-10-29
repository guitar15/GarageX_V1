// File role: Audit record mapping for changes made by an authenticated actor.
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Infrastructure;

public sealed class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid ActorId { get; set; }
    public string Action { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Changes { get; set; } = "";
    public DateTime OccurredUtc { get; set; }
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var entity = model.Entity<AuditEntry>(); entity.ToTable("AuditEntries"); entity.HasKey(x => x.Id);
        entity.Property(x => x.Action).HasMaxLength(80); entity.Property(x => x.EntityId).HasMaxLength(80);
        entity.Property(x => x.Changes).HasColumnType("longtext"); entity.HasIndex(x => new { x.CompanyId, x.BranchId, x.OccurredUtc });
    }
}