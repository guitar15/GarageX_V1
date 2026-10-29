// File role: Database migration, schema and generated-test-database checks.
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class DatabaseFactAttribute : FactAttribute
{
    public DatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GARAGEX_TEST_CONNECTION")))
            Skip = "Set GARAGEX_TEST_CONNECTION to a disposable local MariaDB admin connection.";
    }
}

public sealed class DatabaseTests
{
    [DatabaseFact]
    public async Task Migration_and_EF_persistence_work_on_real_MariaDB()
    {
        var admin = new MySqlConnectionStringBuilder(Environment.GetEnvironmentVariable("GARAGEX_TEST_CONNECTION") ?? throw new InvalidOperationException("Test connection is required."));
        Assert.Contains(admin.Server, new[] { "127.0.0.1", "localhost" });
        Assert.True(string.IsNullOrEmpty(admin.Database), "Test admin connection must not select an existing database.");
        var database = "garagex_test_" + Guid.NewGuid().ToString("N");
        await using var adminConnection = new MySqlConnection(admin.ConnectionString);
        await adminConnection.OpenAsync();
        await using (var version = new MySqlCommand("SELECT VERSION()", adminConnection))
            Assert.StartsWith("11.4.13-MariaDB", (string)(await version.ExecuteScalarAsync())!);
        await using (var create = new MySqlCommand($"CREATE DATABASE `{database}` CHARACTER SET utf8mb4", adminConnection))
            await create.ExecuteNonQueryAsync();
        try
        {
            admin.Database = database;
            var server = new MariaDbServerVersion(new Version(11, 4, 13));
            var appOptions = new DbContextOptionsBuilder<AppDbContext>().UseMySql(admin.ConnectionString, server).Options;
            await using (var app = new AppDbContext(appOptions))
            {
                await app.Database.MigrateAsync();
                Assert.Contains(await app.Database.GetAppliedMigrationsAsync(), x => x.EndsWith("_IdentityAndMasterData"));
                Assert.Empty(await app.Database.GetPendingMigrationsAsync());
            }
            var options = new DbContextOptionsBuilder<ProbeContext>().UseMySql(admin.ConnectionString, server).Options;
            await using (var setup = new ProbeContext(options))
            {
                await setup.Database.ExecuteSqlRawAsync(setup.Database.GenerateCreateScript());
                setup.Probes.Add(new Probe { Id = Guid.NewGuid(), Label = "ทดสอบภาษาไทย", Amount = 123.4567m, Revision = 1 });
                await setup.SaveChangesAsync();
            }
            await using var first = new ProbeContext(options);
            await using var stale = new ProbeContext(options);
            var actual = await first.Probes.SingleAsync();
            var older = await stale.Probes.SingleAsync();
            Assert.Equal("ทดสอบภาษาไทย", actual.Label);
            Assert.Equal(123.4567m, actual.Amount);
            actual.Revision = 2;
            await first.SaveChangesAsync();
            older.Revision = 2;
            older.Amount = 999m;
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => stale.SaveChangesAsync());
        }
        finally
        {
            MySqlConnection.ClearAllPools();
            await using var drop = new MySqlCommand($"DROP DATABASE `{database}`", adminConnection);
            await drop.ExecuteNonQueryAsync();
        }
    }

    private sealed class ProbeContext(DbContextOptions<ProbeContext> options) : DbContext(options)
    {
        public DbSet<Probe> Probes => Set<Probe>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Probe>();
            entity.ToTable("compatibility_probes");
            entity.HasKey(value => value.Id);
            entity.Property(value => value.Label).HasMaxLength(100);
            entity.Property(value => value.Amount).HasPrecision(18, 4);
            entity.Property(value => value.Revision).IsConcurrencyToken();
        }
    }

    private sealed class Probe
    {
        public Guid Id { get; set; }
        public string Label { get; set; } = "";
        public decimal Amount { get; set; }
        public int Revision { get; set; }
    }
}