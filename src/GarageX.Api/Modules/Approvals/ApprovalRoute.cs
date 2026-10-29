// File role: Approval-route drafts and read-only authority readiness.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Approvals;
public sealed class ApprovalRoute : DraftRecord, IBranchDraft { public Guid BranchId { get; set; } public string Operation { get; set; } = ""; public Guid ApproverId { get; set; } }
public sealed record ApprovalInput(string Code, string Name, int Version, string Operation, Guid ApproverId) : IDraftInput;
public static class ApprovalsModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<ApprovalRoute>("ApprovalRouteDrafts"); model.Entity<ApprovalRoute>().Property(x => x.Operation).HasMaxLength(32);
        model.Entity<ApprovalRoute>().HasOne<AppUser>().WithMany().HasForeignKey(x => new { x.CompanyId, x.ApproverId }).HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<ApprovalRoute, ApprovalInput>("/api/approvals/routes", false,
            input => input.Operation is "Accounting" or "Tax" or "Discount" or "Credit" && input.ApproverId != Guid.Empty,
            (entity, input) => { entity.Operation = input.Operation; entity.ApproverId = input.ApproverId; },
            async (db, scope, input) => await db.Set<AppUser>().AnyAsync(x => x.Id == input.ApproverId && x.CompanyId == scope.User.CompanyId && !x.Disabled && !x.MustChangePassword && (x.IsCompanyAdmin || db.Set<BranchMembership>().Any(m => m.UserId == x.Id && m.CompanyId == scope.User.CompanyId && m.BranchId == scope.BranchId))));
        app.MapGet("/api/approvals/routes/readiness", async (HttpContext http, AppDbContext db, ScopeService scopes, int? page, int? pageSize, string? search) =>
        {
            var scope = await scopes.Require(http, permission: "approvals.read");
            var number = page ?? 1; var size = pageSize ?? 20;
            var term = search?.Trim() ?? "";
            if (number is < 1 or > 100000 || size is < 1 or > 100 || term.Length > 80) return ApiError.Result(400, "VALIDATION_FAILED");
            var query = db.Set<ApprovalRoute>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && !x.Archived);
            if (term.Length > 0) query = query.Where(x => x.Code.Contains(term) || x.Name.Contains(term));
            var routes = await query.OrderBy(x => x.Code).Skip((number - 1) * size).Take(size).ToArrayAsync();
            var ids = routes.Select(x => x.ApproverId).Distinct().ToArray();
            var users = await db.Set<AppUser>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && ids.Contains(x.Id)).ToArrayAsync();
            var members = await db.Set<BranchMembership>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && ids.Contains(x.UserId)).Select(x => x.UserId).ToArrayAsync();
            var memberIds = members.ToHashSet();
            var eligible = users.Where(x => !x.Disabled && !x.MustChangePassword && (x.IsCompanyAdmin || memberIds.Contains(x.Id))).Select(x => x.Id).ToHashSet();
            return Results.Ok(new { items = routes.Select(x => new { x.Code, x.Name, x.Operation, x.Version,
                selectedApproverAvailable = eligible.Contains(x.ApproverId), canSubmit = false,
                blockers = (eligible.Contains(x.ApproverId) ? Array.Empty<string>() : new[] { "APPROVER_UNAVAILABLE" })
                    .Concat(new[] { "AUTHORITY_NOT_CONFIRMED", "ROUTE_LIMITS_MISSING", "EFFECTIVE_VERSION_MISSING", "APPROVAL_LIFECYCLE_NOT_IMPLEMENTED", "POLICY_SNAPSHOT_NOT_IMPLEMENTED" }).ToArray()
            }), total = await query.CountAsync(), page = number, pageSize = size });
        }).RequireAuthorization();
    }
}
