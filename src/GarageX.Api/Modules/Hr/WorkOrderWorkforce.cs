using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Hr;
public static class WorkOrderWorkforce
{
    public static async Task<object[]> List(AppDbContext db,AccessScope scope) => await db.Set<Employee>().Where(x=>x.CompanyId==scope.User.CompanyId && x.PrimaryBranchId==scope.BranchId && !x.Archived && x.UserId!=null).Select(x=>(object)new{x.Id,x.Name,x.UserId}).ToArrayAsync();
    // Skill/shift evidence is explicitly manual in the test flow; no availability is invented.
    public static async Task<Employee> RequireTechnician(AppDbContext db,AccessScope scope,Guid? employeeId)
    {
        var employee=await db.Set<Employee>().SingleOrDefaultAsync(x=>x.Id==employeeId&&x.CompanyId==scope.User.CompanyId&&!x.Archived&&x.PrimaryBranchId==scope.BranchId);
        var user=employee?.UserId is {} id?await db.Set<AppUser>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&!x.Disabled&&!x.MustChangePassword):null;
        if(employee is null||user is null||(!user.IsCompanyAdmin&&!await db.Set<BranchMembership>().AnyAsync(x=>x.UserId==user.Id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId)))throw new ApiError(400,"WO_TECHNICIAN_INVALID");
        return employee;
    }
}

