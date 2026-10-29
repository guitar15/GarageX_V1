// File role: Integration-test host, loopback-only generated MariaDB databases, synthetic users and controllable clock.
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MySqlConnector;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class AdjustableClock : TimeProvider
{
    private DateTimeOffset now = DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow() => now;
    public void Advance(TimeSpan time) => now = now.Add(time);
}
internal sealed class LoopbackRequests : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    { app.Use((http, following) => { http.Connection.RemoteIpAddress = IPAddress.Loopback; return following(http); }); next(app); };
}
internal sealed class SecurityApp : IAsyncDisposable
{
    public const string Password = "Only_For_Tests_123!";
    public string Database { get; } = "garagex_test_" + Guid.NewGuid().ToString("N");
    public string SetupCode { get; } = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    public AdjustableClock Clock { get; } = new();
    public WebApplicationFactory<Program> Factory { get; private set; } = null!;
    public HttpClient Admin { get; private set; } = null!;
    public Guid CompanyId { get; private set; }
    public Guid BranchId { get; private set; }
    public Guid AdminId { get; private set; }
    private string connection = "";
    private string adminConnection = "";
    public static Dictionary<string,string?> AuthConfiguration() => new()
    {
        ["Auth:SigningKey"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)), ["Auth:MinimumPasswordLength"] = "12",
        ["Auth:MaxFailedAttempts"] = "5", ["Auth:LockoutMinutes"] = "15", ["Auth:IdleMinutes"] = "30", ["Auth:AbsoluteHours"] = "8", ["Auth:AccessMinutes"] = "5"
    };
    public static async Task<SecurityApp> Create()
    {
        var app = new SecurityApp();
        try
        {
            var builder = new MySqlConnectionStringBuilder(Environment.GetEnvironmentVariable("GARAGEX_TEST_CONNECTION") ?? throw new InvalidOperationException("Test DB required"));
            Assert.Contains(builder.Server, new[] { "localhost", "127.0.0.1" }); Assert.True(string.IsNullOrEmpty(builder.Database));
            app.adminConnection = builder.ConnectionString;
            await using (var connection = new MySqlConnection(app.adminConnection))
            { await connection.OpenAsync(); await using var command = new MySqlCommand($"CREATE DATABASE `{app.Database}` CHARACTER SET utf8mb4",connection); await command.ExecuteNonQueryAsync(); }
            builder.Database = app.Database; app.connection = builder.ConnectionString;
            await using (var db = app.Context()) await db.Database.MigrateAsync();
            var config = AuthConfiguration(); config["ConnectionStrings:GarageX"] = app.connection; config["Auth:SetupTokenHash"] = SessionService.Hash(app.SetupCode);
            app.Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            {
                host.UseEnvironment("Development");
                host.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(config));
                host.ConfigureServices(services => { services.RemoveAll<TimeProvider>(); services.AddSingleton<TimeProvider>(app.Clock); services.AddSingleton<IStartupFilter,LoopbackRequests>(); });
            });
            app.Admin = app.Client();
            var setup = await app.Send(app.Admin,"/api/auth/setup",new {app.SetupCode, CompanyCode="TEST", CompanyName="Integration company", BranchCode="HQ", BranchName="Test branch", UserName="admin", DisplayName="Test admin", Password});
            Assert.Equal(HttpStatusCode.OK,setup.StatusCode);
            Assert.Equal(HttpStatusCode.OK,(await app.Login(app.Admin,"admin")).StatusCode);
            using var profile = JsonDocument.Parse(await app.Admin.GetStringAsync("/api/auth/me"));
            app.CompanyId = profile.RootElement.GetProperty("company").GetProperty("id").GetGuid(); app.AdminId = profile.RootElement.GetProperty("id").GetGuid();
            app.BranchId = profile.RootElement.GetProperty("branches")[0].GetProperty("id").GetGuid();
            app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",app.BranchId.ToString());
            return app;
        }
        catch { await app.DisposeAsync(); throw; }
    }
    public AppDbContext Context() => new(new DbContextOptionsBuilder<AppDbContext>().UseMySql(connection,new MariaDbServerVersion(new Version(11,4,13))).Options);
    public HttpClient Client(bool cookies = true) => Factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = cookies, AllowAutoRedirect = false });
    public async Task<HttpResponseMessage> Send(HttpClient client,string path,object? data = null,HttpMethod? method = null)
    {
        using var token = JsonDocument.Parse(await client.GetStringAsync("/api/auth/csrf"));
        var request = new HttpRequestMessage(method ?? HttpMethod.Post,path) { Content = data is null ? null : JsonContent.Create(data) };
        request.Headers.Add("X-CSRF-TOKEN",token.RootElement.GetProperty("token").GetString());
        return await client.SendAsync(request);
    }
    public Task<HttpResponseMessage> Login(HttpClient client,string userName,string password = Password,string companyCode = "TEST") => Send(client,"/api/auth/login",new {companyCode,userName,password});
    public async Task<(AppUser User,HttpClient Client)> AddUser(string name,string role = "Viewer",bool mustChange = false)
    {
        await using var db = Context();
        var user = new AppUser { CompanyId=CompanyId,UserName=name,NormalizedUserName=name.ToUpperInvariant(),DisplayName=name,MustChangePassword=mustChange };
        user.PasswordHash = Factory.Services.GetRequiredService<IPasswordHasher<AppUser>>().HashPassword(user,Password);
        db.Add(user); db.Add(new BranchMembership { UserId=user.Id,CompanyId=CompanyId,BranchId=BranchId,Role=role }); await db.SaveChangesAsync();
        var client=Client(); Assert.Equal(HttpStatusCode.OK,(await Login(client,name)).StatusCode); client.DefaultRequestHeaders.Add("X-Branch-Id",BranchId.ToString()); return (user,client);
    }
    public async ValueTask DisposeAsync()
    {
        Admin?.Dispose(); if (Factory is not null) await Factory.DisposeAsync();
        if (!string.IsNullOrEmpty(adminConnection))
        {
            await using var connection = new MySqlConnection(adminConnection); await connection.OpenAsync();
            await using var command = new MySqlCommand($"DROP DATABASE IF EXISTS `{Database}`",connection); await command.ExecuteNonQueryAsync();
        }
    }
}