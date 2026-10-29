// File role: Service catalog and price revision integration checks.
using System.Net;
using System.Text.Json;
using GarageX.Api.Modules.Service;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;
public sealed class ServiceCatalogTests
{
    private const string Path = "/api/service/catalog";
    private static ServiceInput Input() => new("S001", "Example service", "Synthetic", "VISIT", null, true, 0, "Test fixture");
    private static ServicePriceInput Price(int version) => new(800.1234m, "THB", "2026-10-12T09:00:00+07:00", null, version, "Draft example");
    [DatabaseFact]
    public async Task Service_versions_preserve_price_unit_snapshot_and_reject_stale_concurrent_writes()
    {
        await using var app = await SecurityApp.Create();
        var created = await app.Send(app.Admin, Path, Input()); Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = json.RootElement.GetProperty("id").GetGuid(); Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("standardHours").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, Path, Input())).StatusCode);
        var concurrent = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => app.Send(app.Admin, $"{Path}/{id}/prices", Price(1))));
        Assert.Single(concurrent, r => r.StatusCode == HttpStatusCode.OK); Assert.Single(concurrent, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.OK, (await app.Send(app.Admin, $"{Path}/{id}", Input() with { UnitCode = "HOUR", StandardHours = 2, Version = 2 }, HttpMethod.Put)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await app.Send(app.Admin, $"{Path}/{id}/prices", Price(3) with { Amount = 900 })).StatusCode);
        using var history = JsonDocument.Parse(await app.Admin.GetStringAsync($"{Path}/{id}/prices?pageSize=1&page=2"));
        Assert.Equal(2, history.RootElement.GetProperty("total").GetInt32());
        var original = history.RootElement.GetProperty("items")[0]; Assert.Equal("VISIT", original.GetProperty("unitCode").GetString());
        Assert.Equal("800.1234", original.GetProperty("amount").GetString()); Assert.Equal(2, original.GetProperty("effectiveFromUtc").GetDateTime().Hour);
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin, $"{Path}/{id}", Input() with { Code = "NEW", Version = 4 }, HttpMethod.Put)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await app.Send(app.Admin, $"{Path}/{id}", Input() with { Enabled = false, Version = 4 }, HttpMethod.Put)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, $"{Path}/{id}/prices", Price(5))).StatusCode);
        using var disabled = JsonDocument.Parse(await app.Admin.GetStringAsync(Path + "?disabled=true")); Assert.Equal(1, disabled.RootElement.GetProperty("total").GetInt32());
        await using var db = app.Context(); Assert.Equal(2, await db.Set<ServicePriceDraft>().CountAsync());
    }
    [DatabaseFact]
    public async Task Service_validation_scope_and_read_only_permissions_hold()
    {
        await using var app = await SecurityApp.Create();
        foreach (var invalid in new[] { Input() with { UnitCode = "FREE-TEXT" }, Input() with { StandardHours = -1 }, Input() with { StandardHours = 0.00001m }, Input() with { Reason = "" } })
            Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin, Path, invalid)).StatusCode);
        using var result = JsonDocument.Parse(await (await app.Send(app.Admin, Path, Input())).Content.ReadAsStringAsync()); var id = result.RootElement.GetProperty("id").GetGuid();
        foreach (var invalid in new[] { Price(1) with { Amount = 0 }, Price(1) with { Amount = -1 }, Price(1) with { Amount = 0.00001m }, Price(1) with { Currency = "INVALID" }, Price(1) with { EffectiveFrom = "2026-10-12T09:00:00" }, Price(1) with { EffectiveTo = "2026-10-12T08:00:00+07:00" }, Price(1) with { Reason = "" } })
            Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin, $"{Path}/{id}/prices", invalid)).StatusCode);
        Guid foreignId;
        await using (var db = app.Context())
        {
            var company = new CompanyRecord { Code = "FOREIGN", Name = "Foreign" }; db.Add(company);
            var foreign = new ServiceDefinition { CompanyId = company.Id, Code = "S001", Name = "Foreign", UnitCode = "VISIT" }; db.Add(foreign); await db.SaveChangesAsync(); foreignId = foreign.Id;
        }
        Assert.Equal(HttpStatusCode.NotFound, (await app.Admin.GetAsync($"{Path}/{foreignId}/prices")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await app.Send(app.Admin, $"{Path}/{foreignId}/prices", Price(1))).StatusCode);
        foreach (var role in new[] { "Viewer", "Editor" })
        {
            var (_, client) = await app.AddUser(role.ToLowerInvariant(), role); using (client)
            {
                using var list = JsonDocument.Parse(await client.GetStringAsync(Path)); Assert.Equal(1, list.RootElement.GetProperty("total").GetInt32());
                Assert.Equal(HttpStatusCode.Forbidden, (await app.Send(client, Path, Input() with { Code = "S002" })).StatusCode);
                Assert.Equal(HttpStatusCode.Forbidden, (await app.Send(client, $"{Path}/{id}/prices", Price(1))).StatusCode);
                client.DefaultRequestHeaders.Remove("X-Branch-Id"); Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Path)).StatusCode);
            }
        }
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Admin.GetAsync(Path + "?pageSize=101")).StatusCode);
        using var anonymous = app.Client(); Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(Path)).StatusCode);
    }
}
