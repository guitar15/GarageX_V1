// File role: Company and branch persistence mapping.
using GarageX.Api.Modules.Auth;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Company;

public sealed class CompanyRecord { public Guid Id { get; set; } = Guid.NewGuid(); public string Code { get; set; } = ""; public string Name { get; set; } = ""; public string Phone {get;set;}=""; public string Email {get;set;}=""; public string Address {get;set;}=""; public string OpeningHours {get;set;}=""; public string LogoUrl {get;set;}=""; public int Version {get;set;}=1; }
public sealed class BranchRecord { public Guid Id { get; set; } = Guid.NewGuid(); public Guid CompanyId { get; set; } public string Code { get; set; } = ""; public string Name { get; set; } = ""; public bool Active { get; set; } = true; public int Version {get;set;}=1; }
public sealed class BranchMembership { public Guid UserId { get; set; } public Guid CompanyId { get; set; } public Guid BranchId { get; set; } public string Role { get; set; } = "Viewer"; }

public static class CompanyModelConfiguration
{
    /// <summary>Map company and branch entities and their database constraints.</summary>
    public static void ConfigureCompany(this ModelBuilder model)
    {
        var company = model.Entity<CompanyRecord>(); company.ToTable("Companies"); company.HasKey(x => x.Id);
        company.Property(x => x.Code).HasMaxLength(32); company.Property(x => x.Name).HasMaxLength(160); company.HasIndex(x => x.Code).IsUnique();
        var branch = model.Entity<BranchRecord>(); branch.ToTable("CompanyBranches"); branch.HasKey(x => x.Id);
        branch.HasAlternateKey(x => new { x.CompanyId, x.Id }); branch.Property(x => x.Code).HasMaxLength(32); branch.Property(x => x.Name).HasMaxLength(160);
        branch.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        branch.HasOne<CompanyRecord>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        var membership = model.Entity<BranchMembership>(); membership.ToTable("CompanyMemberships"); membership.HasKey(x => new { x.UserId, x.BranchId });
        membership.Property(x => x.Role).HasMaxLength(16);
        membership.HasOne<AppUser>().WithMany().HasForeignKey(x => new { x.CompanyId, x.UserId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        membership.HasOne<BranchRecord>().WithMany().HasForeignKey(x => new { x.CompanyId, x.BranchId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
