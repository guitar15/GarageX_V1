// File role: Readiness probe that checks whether the configured MariaDB connection is usable.
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace GarageX.Api.Infrastructure;

public sealed class DatabaseReadinessCheck(IConfiguration configuration) : IHealthCheck
{
    /// <summary>Probe MariaDB connectivity for the readiness endpoint.</summary>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var connectionString = configuration.GetConnectionString("GarageX");
        if (string.IsNullOrWhiteSpace(connectionString))
            return HealthCheckResult.Unhealthy("Database configuration is missing.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(timeout.Token);
            await using var command = new MySqlCommand("SELECT 1", connection) { CommandTimeout = 3 };
            await command.ExecuteScalarAsync(timeout.Token);
            return HealthCheckResult.Healthy();
        }
        catch (Exception exception) when (exception is MySqlException or OperationCanceledException or ArgumentException)
        {
            return HealthCheckResult.Unhealthy("Database is unavailable.");
        }
    }
}