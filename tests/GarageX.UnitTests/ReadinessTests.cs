// File role: Unit checks for readiness and health responses.
using GarageX.Api.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace GarageX.UnitTests;

public sealed class ReadinessTests
{
    [Fact]
    public async Task Missing_configuration_is_unhealthy_without_exception_details()
    {
        var check = new DatabaseReadinessCheck(new ConfigurationBuilder().Build());
        var result = await check.CheckHealthAsync(new HealthCheckContext());
        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.Null(result.Exception);
    }

    [Fact]
    public async Task Invalid_connection_is_unhealthy_without_echoing_secrets()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["ConnectionStrings:GarageX"] = "InvalidOption=secret-value" }).Build();
        var result = await new DatabaseReadinessCheck(config).CheckHealthAsync(new HealthCheckContext());
        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.DoesNotContain("secret-value", result.Description);
        Assert.Null(result.Exception);
    }
}