// File role: Shared draft identity, lifecycle fields and EF mapping conventions.
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Infrastructure;

// Common metadata, not a universal master table: each owner maps its own concrete entity and input contract.
public abstract class DraftRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int Version { get; set; } = 1;
    public bool Archived { get; set; }
    public DateTime UpdatedUtc { get; set; }
}
public interface IBranchDraft { Guid BranchId { get; set; } }
public interface IDraftInput { string Code { get; } string Name { get; } int Version { get; } }
public static class DraftModelConfiguration
{
    /// <summary>Apply shared draft fields, indexes and scope rules to an EF Core entity.</summary>
    public static void ConfigureDraft<T>(this ModelBuilder model, string table, bool companyWide = false) where T : DraftRecord
    {
        var entity = model.Entity<T>(); entity.HasBaseType((Type?)null); entity.ToTable(table); entity.HasKey(x => x.Id);
        entity.Property(x => x.Code).HasMaxLength(32); entity.Property(x => x.Name).HasMaxLength(160); entity.Property(x => x.Version).IsConcurrencyToken();
        entity.HasOne<Modules.Company.CompanyRecord>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        if (companyWide) entity.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        else
        {
            entity.HasIndex("CompanyId", "BranchId", "Code").IsUnique();
            entity.HasOne<Modules.Company.BranchRecord>().WithMany().HasForeignKey("CompanyId", "BranchId").HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        }
    }
}