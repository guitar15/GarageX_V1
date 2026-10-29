// File role: Development-only, side-effect-free CMS publication and notification exercise.
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Cms;

public static class CmsTrial
{
    /// <summary>Simulate a draft's approval and delivery gates without writing or sending anything.</summary>
    public static void Map(WebApplication app)
    {
        if (!app.Environment.IsDevelopment()) return;
        app.MapGet("/api/cms/trial/{id:guid}", async (Guid id, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, permission: "content.read");
            var draft = await db.Set<ContentEntry>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId && !x.Archived);
            if (draft is null) return Results.NotFound();
            var mediaBlocked = !string.IsNullOrWhiteSpace(draft.ImageUrl);
            var steps = new[]
            {
                new { code = "DRAFT", result = "Sample", detail = "Current draft version is copied for simulation only" },
                new { code = "REVIEW", result = "Simulated", detail = "Example reviewer; no user authority granted" },
                new { code = "APPROVAL", result = "Simulated", detail = "Example approver; no approval decision stored" },
                new { code = "MEDIA", result = mediaBlocked ? "Blocked" : "NotRequired", detail = mediaBlocked ? "URL is not a verified media asset" : "Text-only content needs no media" },
                new { code = "PUBLICATION", result = mediaBlocked ? "Blocked" : "Simulated", detail = "No public content or schedule is written" },
                new { code = "NOTIFICATION", result = "Suppressed", detail = "No resolved recipient, consent, rule or delivery channel; nothing sent" }
            };
            return Results.Ok(new { simulationOnly = true, draft.Id, draft.Code, draft.Name, draft.Version, steps, published = false, sent = false });
        }).RequireAuthorization();
    }
}
