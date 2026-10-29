// File role: Authentication, session, CSRF and authorization integration checks.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Tax;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class SecurityTests
{
    [DatabaseFact]
    public async Task Cms_readiness_reports_draft_blockers_without_exposing_media_url()
    {
        await using var app = await SecurityApp.Create();
        var created = await app.Send(app.Admin, "/api/cms/masters/content", new { code = "BANNER-1", name = "Sample banner", version = 0, contentKind = "Banner", body = "Sample only", imageUrl = "https://example.org/sample.png", linkUrl = "", displayOrder = 1, channel = "Website" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var response = await app.Admin.GetAsync("/api/cms/readiness");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        var item = Assert.Single(document.RootElement.GetProperty("items").EnumerateArray());
        Assert.Equal("BANNER-1", item.GetProperty("code").GetString());
        Assert.Contains("CMS_MEDIA_UNVERIFIED", item.GetProperty("blockerCodes").ToString());
        Assert.DoesNotContain("https://example.org/sample.png", body);
        Assert.Equal("NotConfigured", document.RootElement.GetProperty("notification").GetProperty("status").GetString());
        using var trialResponse = await app.Admin.GetAsync($"/api/cms/trial/{item.GetProperty("id").GetGuid()}");
        Assert.Equal(HttpStatusCode.OK, trialResponse.StatusCode);
        using var trial = JsonDocument.Parse(await trialResponse.Content.ReadAsStringAsync());
        Assert.True(trial.RootElement.GetProperty("simulationOnly").GetBoolean());
        Assert.False(trial.RootElement.GetProperty("published").GetBoolean());
        Assert.False(trial.RootElement.GetProperty("sent").GetBoolean());
        Assert.Contains("Blocked", trial.RootElement.GetProperty("steps").ToString());
    }

    [DatabaseFact]
    public async Task Setup_is_one_time_and_mutations_require_CSRF()
    {
        await using var app=await SecurityApp.Create();
        using var anonymous=app.Client();
        Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync("/api/tax/policies")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,(await anonymous.PostAsJsonAsync("/api/auth/login",new {companyCode="TEST",userName="admin",password=SecurityApp.Password})).StatusCode);
        var setup=await app.Send(anonymous,"/api/auth/setup",new {app.SetupCode,CompanyCode="ANOTHER",CompanyName="Another",BranchCode="HQ",BranchName="Branch",UserName="admin",DisplayName="Admin",Password=SecurityApp.Password});
        Assert.Equal(HttpStatusCode.Conflict,setup.StatusCode);
        await using var db=app.Context(); Assert.Equal(1,await db.Set<CompanyRecord>().CountAsync());
        Assert.Equal(HttpStatusCode.Unauthorized,(await app.Login(anonymous,"admin",companyCode:"UNKNOWN")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/tax/policies",new {code="CODE",name="Bad",version=0,rate="7",reference="Test",companyId=Guid.NewGuid()})).StatusCode);
    }

    [DatabaseFact]
    public async Task Lockout_and_logout_revoke_access()
    {
        await using var app=await SecurityApp.Create();
        var (user,client)=await app.AddUser("locked"); using(client)
        {
            for(var index=0;index<5;index++) Assert.Equal(HttpStatusCode.Unauthorized,(await app.Login(client,user.UserName,"Wrong_Password_123!")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized,(await app.Login(client,user.UserName)).StatusCode);
            app.Clock.Advance(TimeSpan.FromMinutes(16));
            using var unlocked=app.Client(); Assert.Equal(HttpStatusCode.OK,(await app.Login(unlocked,user.UserName)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent,(await app.Send(client,"/api/auth/logout")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/auth/me")).StatusCode);
        }
    }

    [DatabaseFact]
    public async Task Five_typed_masters_validate_and_keep_exact_decimals()
    {
        await using var app=await SecurityApp.Create();
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/accounting/accounts",new {code="1000",name="Cash",version=0,accountType="Asset"})).StatusCode);
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/tax/policies",new {code="TAX",name="Tax draft",version=0,rate="7.1234",reference="Test source only"})).StatusCode);
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/pricing/discount-policies",new {code="DISC",name="Discount draft",version=0,discountType="Amount",value="12345678901234.1234",currency="THB"})).StatusCode);
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/billing/credit-policies",new {code="CREDIT",name="Credit draft",version=0,limitAmount="900.1250",termDays=30,currency="THB"})).StatusCode);
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/approvals/routes",new {code="ROUTE",name="Proposed approver",version=0,operation="Credit",approverId=app.AdminId})).StatusCode);
        using var readinessResponse=await app.Admin.GetAsync("/api/approvals/routes/readiness");
        Assert.Equal(HttpStatusCode.OK,readinessResponse.StatusCode);
        using var readiness=JsonDocument.Parse(await readinessResponse.Content.ReadAsStringAsync());
        var route=Assert.Single(readiness.RootElement.GetProperty("items").EnumerateArray());
        Assert.Equal("ROUTE",route.GetProperty("code").GetString());
        Assert.True(route.GetProperty("selectedApproverAvailable").GetBoolean());
        Assert.False(route.GetProperty("canSubmit").GetBoolean());
        Assert.Contains("AUTHORITY_NOT_CONFIRMED",route.GetProperty("blockers").ToString());
        using var json=JsonDocument.Parse(await app.Admin.GetStringAsync("/api/pricing/discount-policies"));
        Assert.Equal("12345678901234.1234",json.RootElement.GetProperty("items")[0].GetProperty("value").GetString());
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/pricing/discount-policies",new {code="BAD",name="Bad percent",version=0,discountType="Percent",value="101",currency="THB"})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/tax/policies",new {code="BAD",name="Bad precision",version=0,rate="1.00001",reference="Test"})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/tax/policies",new {code="tax",name="Duplicate",version=0,rate="1",reference="Test"})).StatusCode);
    }

    [DatabaseFact]
    public async Task Viewer_editor_and_company_branch_boundaries_are_enforced()
    {
        await using var app=await SecurityApp.Create();
        var (_,viewer)=await app.AddUser("viewer"); var (_,editor)=await app.AddUser("editor","Editor");
        using(viewer) using(editor)
        {
            Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync("/api/tax/policies")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,"/api/tax/policies",new {code="X",name="Denied",version=0,rate="1",reference="Test"})).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(editor,"/api/accounting/accounts",new {code="X",name="Denied",version=0,accountType="Asset"})).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,(await editor.GetAsync("/api/company/users")).StatusCode);
            Guid otherBranch; Guid otherTax; Guid foreignBranch;
            await using(var db=app.Context())
            {
                var branch=new BranchRecord {CompanyId=app.CompanyId,Code="OTHER",Name="Other branch"};
                var foreignCompany=new CompanyRecord {Code="FOREIGN",Name="Other company"}; var outside=new BranchRecord {CompanyId=foreignCompany.Id,Code="HQ",Name="Outside"};
                var tax=new TaxPolicy {CompanyId=app.CompanyId,BranchId=branch.Id,Code="HIDDEN",Name="Other branch record",Rate=1,Reference="Test",UpdatedUtc=DateTime.UtcNow};
                db.AddRange(branch,foreignCompany,outside,tax); await db.SaveChangesAsync(); otherBranch=branch.Id;otherTax=tax.Id;foreignBranch=outside.Id;
            }
            Assert.Equal(HttpStatusCode.NotFound,(await app.Send(editor,$"/api/tax/policies/{otherTax}",new {code="HIDDEN",name="Attack",version=1,rate="1",reference="Test"},HttpMethod.Put)).StatusCode);
            editor.DefaultRequestHeaders.Remove("X-Branch-Id");editor.DefaultRequestHeaders.Add("X-Branch-Id",otherBranch.ToString());
            Assert.Equal(HttpStatusCode.Forbidden,(await editor.GetAsync("/api/tax/policies")).StatusCode);
            app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",foreignBranch.ToString());
            Assert.Equal(HttpStatusCode.Forbidden,(await app.Admin.GetAsync("/api/tax/policies")).StatusCode);
        }
    }

    [DatabaseFact]
    public async Task Concurrent_edit_archival_and_audit_are_atomic()
    {
        await using var app=await SecurityApp.Create();
        var created=await app.Send(app.Admin,"/api/tax/policies",new {code="EDIT",name="Draft",version=0,rate="7",reference="Test"});
        using var json=JsonDocument.Parse(await created.Content.ReadAsStringAsync());var id=json.RootElement.GetProperty("id").GetGuid();
        var responses=await Task.WhenAll(app.Send(app.Admin,$"/api/tax/policies/{id}",new {code="EDIT",name="First",version=1,rate="8",reference="Test"},HttpMethod.Put),app.Send(app.Admin,$"/api/tax/policies/{id}",new {code="EDIT",name="Second",version=1,rate="9",reference="Test"},HttpMethod.Put));
        Assert.Single(responses,x=>x.StatusCode==HttpStatusCode.OK);Assert.Single(responses,x=>x.StatusCode==HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/tax/policies/{id}?version=1",method:HttpMethod.Delete)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"/api/tax/policies/{id}?version=2",method:HttpMethod.Delete)).StatusCode);
        await using var db=app.Context();var entity=await db.Set<TaxPolicy>().SingleAsync(x=>x.Id==id);Assert.True(entity.Archived);Assert.Equal(3,entity.Version);
        Assert.Equal(3,await db.Set<AuditEntry>().CountAsync(x=>x.EntityId==id.ToString()));
    }

    [DatabaseFact]
    public async Task Pending_user_must_change_password_and_all_old_sessions_expire()
    {
        await using var app=await SecurityApp.Create();
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/company/users",new {userName="newuser",displayName="New user",initialPassword=SecurityApp.Password,isCompanyAdmin=false,memberships=new[]{new{branchId=app.BranchId,role="Viewer"}}})).StatusCode);
        using var client=app.Client();Assert.Equal(HttpStatusCode.OK,(await app.Login(client,"newuser")).StatusCode);client.DefaultRequestHeaders.Add("X-Branch-Id",app.BranchId.ToString());
        Assert.Equal(HttpStatusCode.Forbidden,(await client.GetAsync("/api/tax/policies")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await app.Send(client,"/api/auth/change-password",new {currentPassword=SecurityApp.Password,newPassword="Changed_For_Test_456!"})).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await app.Login(client,"newuser","Changed_For_Test_456!")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await client.GetAsync("/api/tax/policies")).StatusCode);
    }

    [DatabaseFact]
    public async Task Access_changes_revoke_sessions_and_last_admin_is_protected()
    {
        await using var app=await SecurityApp.Create();var (user,client)=await app.AddUser("revoked","Editor"); using(client)
        {
            var update=await app.Send(app.Admin,$"/api/company/users/{user.Id}",new {displayName=user.DisplayName,isCompanyAdmin=false,disabled=true,version=user.SecurityStamp,memberships=Array.Empty<object>()},HttpMethod.Put);
            Assert.Equal(HttpStatusCode.OK,update.StatusCode);Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/auth/me")).StatusCode);
            await using var db=app.Context();var admin=await db.Set<AppUser>().SingleAsync(x=>x.Id==app.AdminId);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/company/users/{admin.Id}",new {displayName=admin.DisplayName,isCompanyAdmin=false,disabled=true,version=admin.SecurityStamp,memberships=Array.Empty<object>()},HttpMethod.Put)).StatusCode);
        }
    }

    [DatabaseFact]
    public async Task Refresh_replay_revokes_family_and_idle_timeout_is_enforced()
    {
        await using var app=await SecurityApp.Create();using var client=app.Client();
        var login=await app.Login(client,"admin");var refresh=login.Headers.GetValues("Set-Cookie").Single(x=>x.StartsWith("garagex_refresh=")).Split(';')[0];
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(client,"/api/auth/refresh")).StatusCode);
        using var replay=app.Client(false);var csrfResponse=await replay.GetAsync("/api/auth/csrf");
        using var token=JsonDocument.Parse(await csrfResponse.Content.ReadAsStringAsync());
        using var message=new HttpRequestMessage(HttpMethod.Post,"/api/auth/refresh");
        message.Headers.Add("Cookie",csrfResponse.Headers.GetValues("Set-Cookie").Single(x=>x.StartsWith("garagex_csrf=")).Split(';')[0]+"; "+refresh);
        message.Headers.Add("X-CSRF-TOKEN",token.RootElement.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized,(await replay.SendAsync(message)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/auth/me")).StatusCode);
        app.Clock.Advance(TimeSpan.FromMinutes(31));
        Assert.Equal(HttpStatusCode.Unauthorized,(await app.Admin.GetAsync("/api/auth/me")).StatusCode);
    }
}
