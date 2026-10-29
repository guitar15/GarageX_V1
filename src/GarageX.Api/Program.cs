// File role: Application composition root: configures security, MariaDB, middleware, module routes, static assets and health endpoints.
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.AspNetCore.Antiforgery;
using MySqlConnector;
using GarageX.Api.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Build the host from configuration; module schemas are registered in AppDbContext.
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow);
builder.AddGarageXAuth();
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 65536);
builder.Services.AddExceptionHandler<SafeExceptionHandler>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(
    builder.Configuration.GetConnectionString("GarageX") ?? "Server=127.0.0.1;Database=not_configured;User=not_configured",
    new MariaDbServerVersion(Version.Parse(builder.Configuration["Database:ServerVersion"] ?? "11.4.13"))));
builder.Services.AddHealthChecks().AddCheck<DatabaseReadinessCheck>("database", tags: ["ready"]);

var app = builder.Build();
// Log the outcome after handling; never serialize request data or thrown exception messages.
app.Use(async (context, next) =>
{
    var started = System.Diagnostics.Stopwatch.GetTimestamp();
    await next(context);
    app.Logger.LogInformation("HTTP {Method} {Path} returned {StatusCode} in {ElapsedMs} ms; trace {TraceId}",
        context.Request.Method, context.Request.Path.Value, context.Response.StatusCode,
        System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds, context.TraceIdentifier);
});
// Convert expected validation, concurrency and duplicate-key failures into stable API codes.
app.UseExceptionHandler();
app.Use(async (http, next) =>
{
    try { await next(http); }
    catch (BadHttpRequestException error) { await ApiError.Result(error.StatusCode, "VALIDATION_FAILED").ExecuteAsync(http); }
    catch (ApiError error) { await ApiError.Result(error.Status, error.Code).ExecuteAsync(http); }
    catch (DbUpdateConcurrencyException) { await ApiError.Result(409, "VERSION_CONFLICT").ExecuteAsync(http); }
    catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 }) { await ApiError.Result(409, "CODE_EXISTS").ExecuteAsync(http); }
});
// Authenticate first, then enforce route permission and request-rate limits.
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
// All API mutations require CSRF; API responses are never cached by the browser.
app.Use(async (http, next) =>
{
    if (http.Request.Path.StartsWithSegments("/api"))
    {
        http.Response.Headers.CacheControl = "no-store";
        if (!HttpMethods.IsGet(http.Request.Method) && !HttpMethods.IsHead(http.Request.Method) && !HttpMethods.IsOptions(http.Request.Method))
        {
            try { await http.RequestServices.GetRequiredService<IAntiforgery>().ValidateRequestAsync(http); }
            catch (AntiforgeryValidationException) { await ApiError.Result(403, "CSRF_FAILED").ExecuteAsync(http); return; }
        }
    }
    await next(http);
});
// Each owner module maps its own endpoints; the host only composes them.
app.MapAuthEndpoints(); app.MapCompanyEndpoints();
CompanyProfile.Map(app);
GarageX.Api.Modules.Crm.Vehicles.Map(app);
GarageX.Api.Modules.WorkOrders.Intake.Map(app);
GarageX.Api.Modules.Crm.CrmMasterData.Map(app);
GarageX.Api.Modules.Import.MasterImport.Map(app);
GarageX.Api.Modules.Inventory.InventoryMasterData.Map(app);
GarageX.Api.Modules.Purchasing.PurchasingMasterData.Map(app);
GarageX.Api.Modules.Hr.HrMasterData.Map(app);
GarageX.Api.Modules.Hr.Employees.Map(app);
GarageX.Api.Modules.Billing.BillingMasterData.Map(app);
GarageX.Api.Modules.Billing.BillingReadiness.Map(app);
GarageX.Api.Modules.Loyalty.LoyaltyMasterData.Map(app);
GarageX.Api.Modules.Accounting.AccountingMasterData.Map(app);
GarageX.Api.Modules.Cms.CmsMasterData.Map(app);
GarageX.Api.Modules.Cms.CmsReadiness.Map(app);
GarageX.Api.Modules.Cms.CmsTrial.Map(app);
Permissions.Map(app);
GarageX.Api.Modules.Navigation.MenuManagement.Map(app);
GarageX.Api.Modules.Crm.CustomerModule.Map(app);
GarageX.Api.Modules.Service.ServiceCatalog.Map(app);
GarageX.Api.Modules.Accounting.AccountingModule.Map(app); GarageX.Api.Modules.Tax.TaxModule.Map(app);
GarageX.Api.Modules.Pricing.PricingModule.Map(app); GarageX.Api.Modules.Billing.BillingModule.Map(app); GarageX.Api.Modules.Approvals.ApprovalsModule.Map(app);
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
app.MapGet("/api/system/status", async (Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckService health, CancellationToken cancellation) =>
{
    var result = await health.CheckHealthAsync(check => check.Tags.Contains("ready"), cancellation);
    return Results.Ok(new { application = "GarageX", databaseReady = result.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy });
});
app.Run();

public partial class Program;
