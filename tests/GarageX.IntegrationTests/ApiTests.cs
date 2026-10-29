// File role: API availability, status and foundational request-contract integration checks.
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class ApiTests
{
    [Fact]
    public async Task Liveness_does_not_claim_database_readiness()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                SecurityApp.AuthConfiguration().Concat(new Dictionary<string, string?> { ["ConnectionStrings:GarageX"] = "" }))));
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        var readiness = await client.GetAsync("/health/ready");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, readiness.StatusCode);
        Assert.Equal("Unhealthy", await readiness.Content.ReadAsStringAsync());
        Assert.Contains("\"databaseReady\":false", await client.GetStringAsync("/api/system/status"));
    }
}