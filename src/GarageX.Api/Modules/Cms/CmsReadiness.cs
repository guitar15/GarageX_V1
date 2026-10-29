// File role: Scoped, read-only CMS publication checks; no approval or delivery side effects.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Cms;

public static class CmsReadiness
{
    /// <summary>Expose draft-specific blockers without treating a URL as a verified media asset.</summary>
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/cms/readiness", async (HttpContext http, AppDbContext db, ScopeService scopes, IWebHostEnvironment environment, int? page, int? pageSize) =>
        {
            var scope = await scopes.Require(http, permission: "content.read");
            var number = page ?? 1;
            var size = pageSize ?? 20;
            if (number < 1 || number > 100000 || size < 1 || size > 100) return ApiError.Result(400, "VALIDATION_FAILED");
            var drafts = db.Set<ContentEntry>().AsNoTracking()
                .Where(x => x.CompanyId == scope.User.CompanyId && !x.Archived);
            var total = await drafts.CountAsync();
            var items = await drafts.OrderBy(x => x.Code).Skip((number - 1) * size).Take(size)
                .Select(x => new { x.Id, x.Code, x.Name, x.Version, x.ContentKind, x.Channel, x.ImageUrl, x.LinkUrl, x.UpdatedUtc })
                .ToListAsync();
            return Results.Ok(new
            {
                items = items.Select(x => new
                {
                    x.Id, x.Code, x.Name, x.Version, x.ContentKind, x.Channel, x.UpdatedUtc,
                    blockerCodes = (string.IsNullOrWhiteSpace(x.ImageUrl)
                        ? new[] { "CMS_APPROVAL_PENDING", "CMS_AUDIENCE_PENDING", "CMS_SCHEDULE_PENDING" }
                        : new[] { "CMS_APPROVAL_PENDING", "CMS_MEDIA_UNVERIFIED", "CMS_AUDIENCE_PENDING", "CMS_SCHEDULE_PENDING" })
                }),
                total, page = number, pageSize = size, trialAvailable = environment.IsDevelopment(),
                notification = new { status = "NotConfigured", blockerCodes = new[] { "NOTIFICATION_RULE_PENDING", "NOTIFICATION_RECIPIENT_PENDING", "NOTIFICATION_CHANNEL_PENDING" } }
            });
        }).RequireAuthorization();
    }
}
