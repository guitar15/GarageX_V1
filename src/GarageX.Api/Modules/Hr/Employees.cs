// File role: Employee directory and branch-aware workforce records.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Hr;

public sealed class Employee : DraftRecord
{
    public Guid? UserId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? PositionId { get; set; }
    public Guid? PrimaryBranchId { get; set; }
    public Guid? SupervisorId { get; set; }
    public DateOnly? EmployeeStartDate { get; set; }
    public string EmploymentType { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}
public sealed record EmployeeInput(string Code,string Name,int Version,Guid? UserId,Guid? DepartmentId,Guid? PositionId,Guid? PrimaryBranchId,Guid? SupervisorId,DateOnly? EmployeeStartDate,string EmploymentType,string Phone,string Email) : IDraftInput;

public static class Employees
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<Employee>("HrEmployees",true);
        model.Entity<JobPosition>().HasAlternateKey(x=>new{x.CompanyId,x.Id});
        var e=model.Entity<Employee>();e.HasAlternateKey(x=>new{x.CompanyId,x.Id});
        e.HasIndex(x=>new{x.CompanyId,x.UserId}).IsUnique();
        e.HasOne<AppUser>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.UserId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Department>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.DepartmentId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<JobPosition>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.PositionId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<GarageX.Api.Modules.Company.BranchRecord>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.PrimaryBranchId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Employee>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.SupervisorId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.Property(x=>x.EmploymentType).HasMaxLength(16);e.Property(x=>x.Phone).HasMaxLength(32);e.Property(x=>x.Email).HasMaxLength(254);
        e.HasIndex(x=>new{x.CompanyId,x.SupervisorId});
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<Employee,EmployeeInput>("/api/hr/masters/employees",true,
            i=>(i.EmploymentType is "Monthly" or "Daily" or "Hourly")
              &&(!i.EmployeeStartDate.HasValue||(i.EmployeeStartDate.Value.Year>=1950&&i.EmployeeStartDate.Value.Year<=2200))
              &&i.Phone is not null&&i.Phone.Length<=32&&i.Email is not null&&i.Email.Length<=254&&GarageX.Api.Infrastructure.MasterValidation.Phone(i.Phone)&&GarageX.Api.Infrastructure.MasterValidation.Email(i.Email)
              &&(!i.DepartmentId.HasValue||i.DepartmentId.Value!=Guid.Empty)&&(!i.PositionId.HasValue||i.PositionId.Value!=Guid.Empty)&&(!i.PrimaryBranchId.HasValue||i.PrimaryBranchId.Value!=Guid.Empty)&&(!i.SupervisorId.HasValue||i.SupervisorId.Value!=Guid.Empty)&&(!i.UserId.HasValue||i.UserId.Value!=Guid.Empty),
            (e,i)=>{e.UserId=i.UserId;e.DepartmentId=i.DepartmentId;e.PositionId=i.PositionId;e.PrimaryBranchId=i.PrimaryBranchId;e.SupervisorId=i.SupervisorId;e.EmployeeStartDate=i.EmployeeStartDate;e.EmploymentType=i.EmploymentType;e.Phone=i.Phone.Trim();e.Email=i.Email.Trim();},
            validateReferences:async(db,s,i)=>{
                if(i.UserId.HasValue&&!await db.Set<AppUser>().AnyAsync(x=>x.Id==i.UserId&&x.CompanyId==s.User.CompanyId&&!x.Disabled))return false;
                if(i.DepartmentId.HasValue&&!await db.Set<Department>().AnyAsync(x=>x.Id==i.DepartmentId&&x.CompanyId==s.User.CompanyId&&!x.Archived))return false;
                if(i.PositionId.HasValue&&!await db.Set<JobPosition>().AnyAsync(x=>x.Id==i.PositionId&&x.CompanyId==s.User.CompanyId&&!x.Archived&&(!i.DepartmentId.HasValue||x.DepartmentId==i.DepartmentId)))return false;
                if(i.PrimaryBranchId.HasValue&&!await db.Set<GarageX.Api.Modules.Company.BranchRecord>().AnyAsync(x=>x.Id==i.PrimaryBranchId&&x.CompanyId==s.User.CompanyId&&x.Active))return false;
                return !i.SupervisorId.HasValue||await db.Set<Employee>().AnyAsync(x=>x.Id==i.SupervisorId&&x.CompanyId==s.User.CompanyId&&!x.Archived);
            },
            validateChange:(e,i)=>i.SupervisorId!=e.Id&&(!e.UserId.HasValue||e.UserId==i.UserId),
            canArchive:async(db,s,e)=>!await db.Set<Employee>().AnyAsync(x=>x.CompanyId==s.User.CompanyId&&x.SupervisorId==e.Id&&!x.Archived),
            immutableCode:true,redactAudit:true,permission:"employees",
            validateReferencesChange:async(db,s,e,i)=>{
                var seen=new HashSet<Guid>();var next=i.SupervisorId;
                while(next.HasValue){if(next.Value==e.Id||!seen.Add(next.Value))return false;var manager=await db.Set<Employee>().Where(x=>x.Id==next&&x.CompanyId==s.User.CompanyId&&!x.Archived).Select(x=>x.SupervisorId).SingleOrDefaultAsync();if(manager is null&&!await db.Set<Employee>().AnyAsync(x=>x.Id==next&&x.CompanyId==s.User.CompanyId&&!x.Archived))return false;next=manager;}
                return true;
            });
    }
}
