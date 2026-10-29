using System.Net;
using System.Text.Json;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class AutomaticCodeTests
{
    [DatabaseFact]
    public async Task Automatic_master_codes_serialize_concurrent_creates_and_preserve_archived_identity()
    {
        await using var app = await SecurityApp.Create();
        const string path = "/api/crm/masters/brands";
        // Client-supplied codes are ignored on creation.
        Assert.Equal(HttpStatusCode.Created, (await app.Send(app.Admin, path, new { code = "AUTO-000003", name = "Manual", version = 0 })).StatusCode);
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(i => app.Send(app.Admin, path, new { code = "", name = "Automatic " + i, version = 0 })));
        var codes = new List<string>(); Guid id = default;
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            codes.Add(json.RootElement.GetProperty("code").GetString()!);
            id = json.RootElement.GetProperty("id").GetGuid();
        }
        Assert.Contains("AUTO-000002", codes); Assert.Contains("AUTO-000003", codes);
        Assert.Equal(HttpStatusCode.NoContent, (await app.Send(app.Admin, path + "/" + id + "?version=1", new { }, HttpMethod.Delete)).StatusCode);
        var next = await app.Send(app.Admin, path, new { code = "", name = "After archive", version = 0 });
        Assert.Equal(HttpStatusCode.Created, next.StatusCode);
        using var result = JsonDocument.Parse(await next.Content.ReadAsStringAsync());
        Assert.Equal("AUTO-000004", result.RootElement.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, path + "/" + result.RootElement.GetProperty("id").GetGuid(), new { code = "", name = "Cannot regenerate", version = 1 }, HttpMethod.Put)).StatusCode);
    }

    [DatabaseFact]
    public async Task Customers_and_services_generate_codes_only_on_creation()
    {
        await using var app = await SecurityApp.Create();
        var customer = await app.Send(app.Admin, "/api/crm/customers", new { code = "USER-CHOSEN", customerType = "Individual", name = "Sample", active = true, version = 0 });
        Assert.Equal(HttpStatusCode.Created, customer.StatusCode);
        using var c = JsonDocument.Parse(await customer.Content.ReadAsStringAsync());
        Assert.StartsWith("CUS-", c.RootElement.GetProperty("customer").GetProperty("code").GetString());
        var service = await app.Send(app.Admin, "/api/service/catalog", new { code = "USER-CHOSEN", name = "Sample service", unitCode = "JOB", enabled = false, reason = "Test", version = 0 });
        Assert.Equal(HttpStatusCode.OK, service.StatusCode);
        using var s = JsonDocument.Parse(await service.Content.ReadAsStringAsync());
        Assert.StartsWith("SVC-", s.RootElement.GetProperty("code").GetString());
    }
}
