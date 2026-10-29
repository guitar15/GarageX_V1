// File role: Isolated MariaDB checks for the development-only discount approval exercise.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GarageX.Api.Modules.Billing;
using GarageX.Api.Modules.Pricing;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class DiscountPolicySandboxTests
{
    [DatabaseFact]
    public async Task Synthetic_policy_requires_separate_approver_effective_window_and_immutable_use_snapshot()
    {
        await using var app = await SecurityApp.Create();
        var (approver, approverClient) = await app.AddUser("policy-approver", "Editor");
        var (_, viewer) = await app.AddUser("policy-viewer");
        using (approverClient) using (viewer)
        {
            var create = await app.Send(app.Admin, "/api/pricing/discount-policies", new DiscountInput("SAMPLE-DISC", "Sample discount", 0, "Percent", 10, "THB"));
            Assert.Equal(HttpStatusCode.Created, create.StatusCode);
            var draft = (await create.Content.ReadFromJsonAsync<DiscountPolicy>())!;
            var start = app.Clock.GetUtcNow().AddMinutes(1).ToOffset(TimeSpan.FromHours(7)).ToString("O");
            var end = app.Clock.GetUtcNow().AddMinutes(3).ToOffset(TimeSpan.FromHours(7)).ToString("O");
            var submit = new DiscountSimulationSubmit(Guid.NewGuid(), draft.Version, start, end, "Synthetic policy check", approver.Id);
            var path = $"/api/pricing/discount-sandbox/{draft.Id}/submit";
            var revision = await Revision(await app.Send(app.Admin, path, submit));
            Assert.Equal("InReview", revision.GetProperty("status").GetString());
            Assert.Equal(revision.GetProperty("id").GetGuid(), (await Revision(await app.Send(app.Admin, path, submit))).GetProperty("id").GetGuid());
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, path, submit with { ChangeReason = "Changed" })).StatusCode);
            var id = revision.GetProperty("id").GetGuid();
            var prefix = $"/api/pricing/discount-sandbox/{id}/";
            Assert.Equal(HttpStatusCode.Forbidden, (await app.Send(app.Admin, prefix + "review", new DiscountSimulationAction(Guid.NewGuid(), 1))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await app.Send(viewer, prefix + "review", new DiscountSimulationAction(Guid.NewGuid(), 1))).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(approverClient, prefix + "approve", new DiscountSimulationAction(Guid.NewGuid(), 1))).StatusCode);
            var reviewed = await Revision(await app.Send(approverClient, prefix + "review", new DiscountSimulationAction(Guid.NewGuid(), 1)));
            Assert.Equal("PendingApproval", reviewed.GetProperty("status").GetString());
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(approverClient, prefix + "approve", new DiscountSimulationAction(Guid.NewGuid(), 1))).StatusCode);
            var approved = await Revision(await app.Send(approverClient, prefix + "approve", new DiscountSimulationAction(Guid.NewGuid(), 2)));
            Assert.Equal("Approved", approved.GetProperty("status").GetString());
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(approverClient, prefix + "publish", new DiscountSimulationAction(Guid.NewGuid(), 3))).StatusCode);
            var published = await Revision(await app.Send(app.Admin, prefix + "publish", new DiscountSimulationAction(Guid.NewGuid(), 3)));
            Assert.Equal("Published", published.GetProperty("status").GetString());
            var evaluate = new DiscountSimulationEvaluate(Guid.NewGuid(), draft.Code, start, "SYNTHETIC-WO-1");
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, "/api/pricing/discount-sandbox/evaluate", evaluate)).StatusCode);
            app.Clock.Advance(TimeSpan.FromMinutes(2));
            var snapshot = await Snapshot(await app.Send(app.Admin, "/api/pricing/discount-sandbox/evaluate", evaluate));
            Assert.Equal("10.0000", snapshot.GetProperty("value").GetString());
            Assert.Equal(id, snapshot.GetProperty("revisionId").GetGuid());
            Assert.Equal(snapshot.GetProperty("id").GetGuid(), (await Snapshot(await app.Send(app.Admin, "/api/pricing/discount-sandbox/evaluate", evaluate))).GetProperty("id").GetGuid());
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, "/api/pricing/discount-sandbox/evaluate", evaluate with { TransactionReference = "SYNTHETIC-WO-2" })).StatusCode);
            var update = await app.Send(app.Admin, $"/api/pricing/discount-policies/{draft.Id}", new DiscountInput(draft.Code, draft.Name, draft.Version, "Percent", 20, "THB"), HttpMethod.Put);
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            await using (var db = app.Context())
            {
                Assert.Equal(10, (await db.Set<DiscountSimulationRevision>().SingleAsync()).Value);
                Assert.Equal(10, (await db.Set<DiscountSimulationSnapshot>().SingleAsync()).Value);
                Assert.Equal(4, await db.Set<DiscountSimulationEvent>().CountAsync());
                Assert.Empty(await db.Set<CreditPolicy>().ToListAsync());
            }
            app.Clock.Advance(TimeSpan.FromMinutes(2));
            Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, "/api/pricing/discount-sandbox/evaluate", evaluate with { RequestId = Guid.NewGuid(), ApplicableAt = end })).StatusCode);
            Guid other; await using (var db = app.Context()) { var branch = new BranchRecord { CompanyId = app.CompanyId, Code = "POLICY-B", Name = "Other branch" }; db.Add(branch); await db.SaveChangesAsync(); other = branch.Id; }
            app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id"); app.Admin.DefaultRequestHeaders.Add("X-Branch-Id", other.ToString());
            Assert.Equal(HttpStatusCode.NotFound, (await app.Send(app.Admin, path, submit with { RequestId = Guid.NewGuid() })).StatusCode);
        }
    }

    private static async Task<JsonElement> Revision(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.Clone();
    }
    private static Task<JsonElement> Snapshot(HttpResponseMessage response) => Revision(response);
}
