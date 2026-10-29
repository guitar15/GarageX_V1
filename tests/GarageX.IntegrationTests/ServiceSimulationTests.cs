// File role: Read-only service-price simulation integration checks.
using System.Net;
using System.Text.Json.Nodes;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class ServiceSimulationTests
{
    private static async Task<JsonObject> Read(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }
    private static async Task<(ServiceDefinition Service, ServicePriceDraft Price)> Seed(SecurityApp app)
    {
        await using var db=app.Context();
        var service=new ServiceDefinition {CompanyId=app.CompanyId,Code="SIM",Name="Simulation fixture",UnitCode="JOB",StandardHours=3};
        var price=new ServicePriceDraft {CompanyId=app.CompanyId,ServiceId=service.Id,Revision=1,Amount=800.1234m,Currency="THB",UnitCode="JOB",EffectiveFromUtc=new DateTime(2026,10,1,0,0,0,DateTimeKind.Utc),EffectiveToUtc=new DateTime(2026,11,1,0,0,0,DateTimeKind.Utc),CreatedBy=app.AdminId,Reason="Synthetic"};
        db.AddRange(service,price);await db.SaveChangesAsync();return(service,price);
    }
    private static string Path(Guid id)=>$"/api/service/catalog/{id}/prices/simulate";
    private static ServiceSimulationInput Input(Guid price)=>new(price,1,2.1234m,"2026-10-15T09:00:00+07:00");

    [DatabaseFact]
    public async Task Simulation_returns_exact_arithmetic_and_pending_actions_without_domain_writes()
    {
        await using var app=await SecurityApp.Create();var (service,price)=await Seed(app);
        await using var db=app.Context();var auditCount=await db.Set<AuditEntry>().CountAsync();
        var result=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id)));
        Assert.Equal("1698.98202756",result["unroundedAmount"]!.GetValue<string>());
        Assert.Equal("JOB",result["unitCode"]!.GetValue<string>());
        Assert.Equal(1,result["revision"]!.GetValue<int>());
        Assert.Empty(result["issues"]!.AsArray());Assert.False(result["canSubmit"]!.GetValue<bool>());
        Assert.Contains("SIM_AUTHORITY_PENDING",result["missingPolicy"]!.AsArray().Select(x=>x!.GetValue<string>()));
        Assert.Contains("SIM_ROUNDING_PENDING",result["missingPolicy"]!.AsArray().Select(x=>x!.GetValue<string>()));
        var repeat=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id)));
        Assert.Equal(result.ToJsonString(),repeat.ToJsonString());
        Assert.Equal(auditCount,await db.Set<AuditEntry>().CountAsync());
        Assert.Equal(1,await db.Set<ServicePriceDraft>().CountAsync());Assert.Equal(1,(await db.Set<ServiceDefinition>().SingleAsync()).Version);
        var missing=await Read(await app.Send(app.Admin,Path(service.Id),new ServiceSimulationInput(null,1,null,null)));
        Assert.Null(missing["unroundedAmount"]);Assert.Equal(3,missing["issues"]!.AsArray().Count);
        foreach(var quantity in new[]{0m,-1m,1000001m,0.00001m}) {
            var invalid=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{Quantity=quantity}));
            Assert.Null(invalid["unroundedAmount"]);Assert.Contains("SIM_QUANTITY_REQUIRED",invalid["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        }
        var maximum=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{Quantity=1000000m}));
        Assert.Equal("800123400",maximum["unroundedAmount"]!.GetValue<string>());
    }

    [DatabaseFact]
    public async Task Simulation_checks_intervals_overlap_units_disabled_and_stale_versions()
    {
        await using var app=await SecurityApp.Create();var (service,price)=await Seed(app);
        foreach(var time in new[]{"2026-09-30T23:59:59Z","2026-11-01T00:00:00Z"}) {
            var result=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{At=time}));
            Assert.Contains("SIM_OUTSIDE_PERIOD",result["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        }
        var boundary=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{At="2026-10-01T07:00:00+07:00"}));Assert.Empty(boundary["issues"]!.AsArray());
        var noZone=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{At="2026-10-15T09:00:00"}));Assert.Contains("SIM_TIME_REQUIRED",noZone["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        await using(var db=app.Context()) {
            db.Add(new ServicePriceDraft {CompanyId=app.CompanyId,ServiceId=service.Id,Revision=2,Amount=900,Currency="THB",UnitCode="JOB",EffectiveFromUtc=price.EffectiveToUtc!.Value,CreatedBy=app.AdminId,Reason="Adjacent"});await db.SaveChangesAsync();
        }
        var adjacent=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id)));Assert.DoesNotContain("SIM_OVERLAP",adjacent["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        await using(var db=app.Context()) {
            await db.Set<ServicePriceDraft>().Where(x=>x.Id==price.Id).ExecuteUpdateAsync(x=>x.SetProperty(p=>p.EffectiveToUtc,(DateTime?)null));
            await db.Set<ServicePriceDraft>().Where(x=>x.Revision==2).ExecuteUpdateAsync(x=>x.SetProperty(p=>p.EffectiveFromUtc,price.EffectiveFromUtc));
            await db.Set<ServiceDefinition>().Where(x=>x.Id==service.Id).ExecuteUpdateAsync(x=>x.SetProperty(s=>s.UnitCode,"HOUR"));
        }
        var changed=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id)));Assert.Null(changed["unroundedAmount"]);
        Assert.Contains("SIM_OVERLAP",changed["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));Assert.Contains("SIM_UNIT_CHANGED",changed["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        await using(var db=app.Context()) await db.Set<ServiceDefinition>().Where(x=>x.Id==service.Id).ExecuteUpdateAsync(x=>x.SetProperty(s=>s.Enabled,false));
        var disabled=await Read(await app.Send(app.Admin,Path(service.Id),Input(price.Id)));Assert.Contains("SERVICE_DISABLED",disabled["issues"]!.AsArray().Select(x=>x!.GetValue<string>()));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,Path(service.Id),Input(price.Id) with{Version=0})).StatusCode);
    }

    [DatabaseFact]
    public async Task Simulation_requires_authenticated_read_scope_and_never_accepts_foreign_prices()
    {
        await using var app=await SecurityApp.Create();var (service,price)=await Seed(app);
        Guid foreignId,foreignPrice;
        await using(var db=app.Context()) {
            var company=new CompanyRecord{Code="OTHER",Name="Other"};var other=new ServiceDefinition{CompanyId=company.Id,Code="OTHER",Name="Other",UnitCode="JOB"};
            var otherPrice=new ServicePriceDraft{CompanyId=company.Id,ServiceId=other.Id,Revision=1,Amount=1,Currency="THB",UnitCode="JOB",EffectiveFromUtc=price.EffectiveFromUtc};
            db.AddRange(company,other,otherPrice);await db.SaveChangesAsync();foreignId=other.Id;foreignPrice=otherPrice.Id;
        }
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,Path(foreignId),Input(foreignPrice))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,Path(service.Id),Input(foreignPrice))).StatusCode);
        var (_,viewer)=await app.AddUser("sim-viewer");using(viewer) {
            await Read(await app.Send(viewer,Path(service.Id),Input(price.Id)));
            viewer.DefaultRequestHeaders.Remove("X-Branch-Id");Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,Path(service.Id),Input(price.Id))).StatusCode);
        }
        using var anonymous=app.Client();Assert.Equal(HttpStatusCode.Unauthorized,(await app.Send(anonymous,Path(service.Id),Input(price.Id))).StatusCode);
    }
}
