// File role: Resolves authenticated company/branch scope and enforces write permissions.
using System.Security.Claims;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Company;

public sealed record AccessScope(AppUser User, Guid BranchId, string Role);
public sealed class ScopeService(AppDbContext db, SessionService sessions)
{
    /// <summary>Resolve caller scope and enforce the requested permission and write/admin requirements.</summary>
    public async Task<AccessScope> Require(HttpContext http, bool write = false, bool companyAdmin = false, string? permission = null)
    {
        var id = Guid.Parse(http.User.FindFirstValue("sub")!);
        var user = await sessions.Authenticate(http.User) ?? throw new ApiError(401, "SESSION_EXPIRED");
        if (user.Disabled) throw new ApiError(401, "SESSION_EXPIRED");
        if (user.MustChangePassword) throw new ApiError(403, "PASSWORD_CHANGE_REQUIRED");
        if (!Guid.TryParse(http.Request.Headers["X-Branch-Id"], out var branchId) || !await db.Set<BranchRecord>().AnyAsync(x => x.Id == branchId && x.CompanyId == user.CompanyId && x.Active)) throw new ApiError(403, "SCOPE_FORBIDDEN");
        var role = user.IsCompanyAdmin ? "Admin" : await db.Set<BranchMembership>().Where(x => x.UserId == id && x.CompanyId == user.CompanyId && x.BranchId == branchId).Select(x => x.Role).SingleOrDefaultAsync();
        if (role is null) throw new ApiError(403, "PERMISSION_DENIED");
        if (permission is null ? (companyAdmin && !user.IsCompanyAdmin) || (write && role == "Viewer") : !(await Permissions.Effective(db,user,branchId,role)).Contains(permission)) throw new ApiError(403, "PERMISSION_DENIED");
        var sessionId = Guid.Parse(http.User.FindFirstValue("sid")!);
        await db.Set<LoginSession>().Where(x => x.Id == sessionId && !x.Revoked).ExecuteUpdateAsync(update => update.SetProperty(x => x.LastSeenUtc, sessions.Now));
        return new AccessScope(user, branchId, role);
    }
    /// <summary>Serialize company-scoped mutations before rechecking state.</summary>
    public async Task LockCompany(HttpContext http)
    {
        var companyId = ((AppUser)http.Items["CurrentUser"]!).CompanyId;
        await db.Set<CompanyRecord>().FromSqlInterpolated($"SELECT * FROM Companies WHERE Id = {companyId} FOR UPDATE").ToListAsync();
    }
}
