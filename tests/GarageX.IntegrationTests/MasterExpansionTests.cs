// File role: Expanded owner master-data validation and reference checks.
using System.Net;
using System.Text.Json.Nodes;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Inventory;
using GarageX.Api.Modules.Navigation;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;
public sealed class MasterExpansionTests
{
    [DatabaseFact]
    public async Task Archive_preview_is_scoped_versioned_and_rechecked_at_mutation()
    {
        await using var app = await SecurityApp.Create();
        const string path = "/api/inventory/masters/units";
        var unit = await Read(await app.Send(app.Admin,path,new UnitOfMeasureInput("EA","Each",0,0)));
        var id = Guid.Parse(unit["id"]!.GetValue<string>());
        var previewPath = $"{path}/{id}/archive-preview?version=1";
        var preview = await Read(await app.Admin.GetAsync(previewPath));
        Assert.True(preview["canArchive"]!.GetValue<bool>());
        Assert.Equal(HttpStatusCode.Conflict,(await app.Admin.GetAsync($"{path}/{id}/archive-preview?version=0")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync($"{path}/{Guid.NewGuid()}/archive-preview?version=1")).StatusCode);
        await using(var foreignDb = app.Context()) {
            var company = new CompanyRecord { Code="OTHER",Name="Other company" };
            var foreign = new UnitOfMeasure { CompanyId=company.Id,Code="EA",Name="Private unit" };
            foreignDb.AddRange(company,foreign); await foreignDb.SaveChangesAsync();
            Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync($"{path}/{foreign.Id}/archive-preview?version=1")).StatusCode);
        }
        var (_,viewer) = await app.AddUser("preview-reader");
        using(viewer) Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync(previewPath)).StatusCode);
        await Read(await app.Send(app.Admin,"/api/inventory/masters/items",new ItemInput("PART","Part",0,id,0,"None")));
        preview = await Read(await app.Admin.GetAsync(previewPath));
        Assert.False(preview["canArchive"]!.GetValue<bool>());
        Assert.Equal("MASTER_IN_USE",preview["blockerCode"]!.GetValue<string>());
        Assert.False(preview.ContainsKey("references"));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"{path}/{id}?version=1",method:HttpMethod.Delete)).StatusCode);
        await using var db = app.Context();
        Assert.False((await db.Set<UnitOfMeasure>().SingleAsync(x=>x.Id==id)).Archived);
    }

    [DatabaseFact]
    public async Task Original_policy_and_account_codes_are_immutable()
    {
        await using var app = await SecurityApp.Create();
        var cases = new (string Path, JsonObject Input)[] {
            ("/api/accounting/accounts",new(){["accountType"]="Asset"}),
            ("/api/tax/policies",new(){["rate"]="7",["reference"]="Fictional test"}),
            ("/api/pricing/discount-policies",new(){["discountType"]="Amount",["value"]="10",["currency"]="THB"}),
            ("/api/billing/credit-policies",new(){["limitAmount"]="100",["termDays"]=30,["currency"]="THB"}),
            ("/api/approvals/routes",new(){["operation"]="Tax",["approverId"]=app.AdminId.ToString()})
        };
        foreach(var (path,input) in cases) {
            input["code"]="ORIGINAL"; input["name"]="Test draft"; input["version"]=0;
            var saved = await Read(await app.Send(app.Admin,path,input));
            var target = path+"/"+saved["id"]!.GetValue<string>();
            input["version"]=1; input["code"]="CHANGED";
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,target,input,HttpMethod.Put)).StatusCode);
            input["code"]="ORIGINAL"; input["name"]="Updated draft";
            var updated = await Read(await app.Send(app.Admin,target,input,HttpMethod.Put));
            Assert.Equal(2,updated["version"]!.GetValue<int>());
            Assert.Equal("ORIGINAL",updated["code"]!.GetValue<string>());
        }
    }

    private static async Task<JsonObject> Read(HttpResponseMessage response)
    {
        var body=await response.Content.ReadAsStringAsync();Assert.True(response.IsSuccessStatusCode,$"{response.StatusCode}: {body}");return JsonNode.Parse(body)!.AsObject();
    }
    [DatabaseFact]
    public async Task All_owner_fixtures_roundtrip_versions_and_archive_in_dependency_order()
    {
        await using var app=await SecurityApp.Create();
        var rows=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"Fixtures/local-owner-masters.json")))!.AsArray();
        var ids=new Dictionary<string,string>();
        foreach(var row in rows){
            var input=row!["input"]!.AsObject();var path=row["path"]!.GetValue<string>();var key=row["key"]!.GetValue<string>();
            foreach(var reference in row["references"]?.AsObject()??new JsonObject())input[reference.Key]=ids[reference.Value!.GetValue<string>()];
            var response=await Read(await app.Send(app.Admin,path,input));var saved=response["customer"]?.AsObject()??response;ids[key]=saved["id"]!.GetValue<string>();
            Assert.Equal(1,saved["version"]!.GetValue<int>());
            if(!path.Contains("/masters/"))continue;
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input)).StatusCode);
            input["version"]=1;input["name"]=input["name"]!.GetValue<string>()+" edited";
            var updated=await Read(await app.Send(app.Admin,path+"/"+ids[key],input,HttpMethod.Put));Assert.Equal(2,updated["version"]!.GetValue<int>());
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path+"/"+ids[key],input,HttpMethod.Put)).StatusCode);
            var fetched=await Read(await app.Admin.GetAsync(path+"/"+ids[key]));Assert.Equal(updated["name"]!.GetValue<string>(),fetched["name"]!.GetValue<string>());
        }
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/inventory/masters/units/{ids["units"]}?version=2",method:HttpMethod.Delete)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/accounting/accounts/{ids["debit"]}?version=1",method:HttpMethod.Delete)).StatusCode);
        foreach(var row in rows.Reverse()){
            var path=row!["path"]!.GetValue<string>();if(!path.Contains("/masters/"))continue;
            var id=ids[row["key"]!.GetValue<string>()];Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"{path}/{id}?version=2",method:HttpMethod.Delete)).StatusCode);
            var list=await Read(await app.Admin.GetAsync(path+"?archived=true"));Assert.NotEmpty(list["items"]!.AsArray());
        }
    }
    [DatabaseFact]
    public async Task Item_identity_precision_and_company_branch_references_are_enforced()
    {
        await using var app=await SecurityApp.Create();
        var unit=await Read(await app.Send(app.Admin,"/api/inventory/masters/units",new UnitOfMeasureInput("EA","Each",0,0)));var id=Guid.Parse(unit["id"]!.GetValue<string>());
        var path="/api/inventory/masters/items";var input=new ItemInput("PART","Part",0,id,0,"Serial");
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{QuantityScale=1})).StatusCode);
        var item=await Read(await app.Send(app.Admin,path,input));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path+"/"+item["id"]!.GetValue<string>(),input with{Version=1,TrackingMode="None"},HttpMethod.Put)).StatusCode);
        Guid foreignUnit,otherWarehouse;
        await using(var db=app.Context()){
            var company=new CompanyRecord{Code="OUTSIDE",Name="Outside"};db.Add(company);var u=new UnitOfMeasure{CompanyId=company.Id,Code="EA",Name="Outside"};db.Add(u);
            var branch=new BranchRecord{CompanyId=app.CompanyId,Code="B2",Name="Second"};db.Add(branch);var w=new Warehouse{CompanyId=app.CompanyId,BranchId=branch.Id,Code="W",Name="Other",Location="Test"};db.Add(w);await db.SaveChangesAsync();foreignUnit=u.Id;otherWarehouse=w.Id;
        }
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{Code="FOREIGN",BaseUnitId=foreignUnit})).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync("/api/inventory/masters/units/"+foreignUnit)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/inventory/masters/bins",new StorageBinInput("BIN","Bin",0,otherWarehouse))).StatusCode);
        var (_,viewer)=await app.AddUser("reader");using(viewer){Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,path,input)).StatusCode);Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync("/api/hr/masters/compensationRules")).StatusCode);}
    }
    [DatabaseFact]
    public async Task Employee_master_is_company_scoped_redacts_personal_audit_and_rejects_reporting_cycles()
    {
        await using var app=await SecurityApp.Create();const string path="/api/hr/masters/employees";
        var managerInput=new GarageX.Api.Modules.Hr.EmployeeInput("EMP-A","Manager",0,app.AdminId,null,null,app.BranchId,null,new DateOnly(2026,1,1),"Monthly","0812345678","private@example.test");
        var manager=await Read(await app.Send(app.Admin,path,managerInput));var managerId=Guid.Parse(manager["id"]!.GetValue<string>());
        Assert.Equal("2026-01-01",manager["employeeStartDate"]!.GetValue<string>());
        var accountReference=await Read(await app.Admin.GetAsync("/api/company/users/"+app.AdminId));Assert.Equal("admin",accountReference["code"]!.GetValue<string>());Assert.False(accountReference.ContainsKey("passwordHash"));
        using(var db=app.Context()){var audit=await db.Set<AuditEntry>().Where(x=>x.EntityId==managerId.ToString()).SingleAsync();Assert.DoesNotContain("private@example.test",audit.Changes);Assert.DoesNotContain("0812345678",audit.Changes);}
        var employeeInput=new GarageX.Api.Modules.Hr.EmployeeInput("EMP-B","Employee",0,null,null,null,null,managerId,new DateOnly(2026,2,1),"Daily","","");
        var employee=await Read(await app.Send(app.Admin,path,employeeInput));var employeeId=Guid.Parse(employee["id"]!.GetValue<string>());
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path+"/"+managerId,managerInput with{Version=1,SupervisorId=employeeId},HttpMethod.Put)).StatusCode);
        var (_,viewer)=await app.AddUser("hr-viewer");using(viewer)Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync(path)).StatusCode);
        var duplicateAccount=managerInput with{Code="EMP-C",Name="Duplicate account",UserId=app.AdminId};
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,duplicateAccount)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"{path}/{managerId}?version=1",method:HttpMethod.Delete)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,employeeInput with{Code="BAD",PrimaryBranchId=Guid.NewGuid()})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path+"/"+managerId,managerInput with{Version=1,UserId=null},HttpMethod.Put)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"{path}/{employeeId}?version=1",method:HttpMethod.Delete)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"{path}/{managerId}?version=1",method:HttpMethod.Delete)).StatusCode);
    }
    [DatabaseFact]
    public async Task Employee_references_guard_archive_and_do_not_cross_company_or_grant_access()
    {
        await using var app=await SecurityApp.Create();const string path="/api/hr/masters/employees";
        Guid departmentId,positionId,branchId,foreignEmployeeId,foreignUserId;
        await using(var db=app.Context()){
            var department=new GarageX.Api.Modules.Hr.Department{CompanyId=app.CompanyId,Code="D",Name="Department"};
            var position=new GarageX.Api.Modules.Hr.JobPosition{CompanyId=app.CompanyId,Code="P",Name="Position",DepartmentId=department.Id};
            var branch=new BranchRecord{CompanyId=app.CompanyId,Code="EMP",Name="Employee branch"};
            var foreign=new CompanyRecord{Code="FOREIGN",Name="Foreign company"};
            var employee=new GarageX.Api.Modules.Hr.Employee{CompanyId=foreign.Id,Code="F",Name="Foreign employee",EmploymentType="Daily"};
            var foreignUser=new AppUser{CompanyId=foreign.Id,UserName="foreign",NormalizedUserName="FOREIGN",DisplayName="Foreign"};
            db.AddRange(department,position,branch,foreign,employee,foreignUser);await db.SaveChangesAsync();
            departmentId=department.Id;positionId=position.Id;branchId=branch.Id;foreignEmployeeId=employee.Id;foreignUserId=foreignUser.Id;
        }
        var (user,viewer)=await app.AddUser("employee");using(viewer){
            var input=new GarageX.Api.Modules.Hr.EmployeeInput("EMP","Employee",0,user.Id,departmentId,positionId,branchId,null,null,"Hourly","","");
            var saved=await Read(await app.Send(app.Admin,path,input));var id=saved["id"]!.GetValue<string>();Assert.Null(saved["employeeStartDate"]);
            Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync(path)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync(path+"/"+foreignEmployeeId)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync("/api/company/users/"+foreignUserId)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{Code="OTHER",UserId=foreignUserId})).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{Code="OTHER",UserId=null,SupervisorId=foreignEmployeeId})).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/hr/masters/positions/{positionId}?version=1",method:HttpMethod.Delete)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/hr/masters/departments/{departmentId}?version=1",method:HttpMethod.Delete)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/company/branches/"+branchId,new BranchUpdateInput("Employee branch",false,1),HttpMethod.Put)).StatusCode);
            await Read(await app.Send(app.Admin,path+"/"+id,input with{Version=1,Name="Edited"},HttpMethod.Put));
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path+"/"+id,input with{Version=1},HttpMethod.Put)).StatusCode);
        }
    }
    [DatabaseFact]
    public async Task Custom_roles_require_known_grants_and_revoke_sessions_on_assignment_and_role_change()
    {
        await using var app=await SecurityApp.Create();var (user,client)=await app.AddUser("worker");using(client){
            var roleInput=new RoleInput("PARTS","Parts maintainer",true,0,["items.read","items.write"]);
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/auth/roles",roleInput with{Permissions=["items.write"]})).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/auth/roles",roleInput with{Permissions=["root.admin"]})).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(client,"/api/auth/roles",roleInput)).StatusCode);
            var role=await Read(await app.Send(app.Admin,"/api/auth/roles",roleInput));var id=Guid.Parse(role["id"]!.GetValue<string>());
            var assignment=new RoleAssignmentInput(user.Id,app.BranchId,[id],user.SecurityStamp);
            Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,"/api/auth/roles/assignments",assignment)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/auth/roles/assignments",assignment)).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/navigation/menus/effective")).StatusCode);
            Assert.Equal(HttpStatusCode.OK,(await app.Login(client,"worker")).StatusCode);
            var grants=await Read(await client.GetAsync("/api/navigation/menus/effective"));Assert.Contains(grants["permissions"]!.AsArray(),x=>x!.GetValue<string>()=="items.write");
            Assert.DoesNotContain(grants["permissions"]!.AsArray(),x=>x!.GetValue<string>()=="items.archive");
            await Read(await app.Send(app.Admin,"/api/auth/roles/"+id,roleInput with{Version=1,Active=false},HttpMethod.Put));
            Assert.Equal(HttpStatusCode.Unauthorized,(await client.GetAsync("/api/navigation/menus/effective")).StatusCode);
            Assert.Equal(HttpStatusCode.OK,(await app.Login(client,"worker")).StatusCode);
            grants=await Read(await client.GetAsync("/api/navigation/menus/effective"));Assert.DoesNotContain(grants["permissions"]!.AsArray(),x=>x!.GetValue<string>()=="items.write");
        }
    }
    [DatabaseFact]
    public async Task Menu_cycles_parent_visibility_route_allowlist_and_soft_delete_do_not_grant_access()
    {
        await using var app=await SecurityApp.Create();const string path="/api/navigation/menus";
        var groupInput=new MenuInput("GROUP","กลุ่ม","Group",null,"Group","","","settings",0,true,0);
        var group=await Read(await app.Send(app.Admin,path,groupInput));var groupId=Guid.Parse(group["id"]!.GetValue<string>());
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path+"/"+groupId,groupInput with{Version=1,ParentId=groupId},HttpMethod.Put)).StatusCode);
        var linkInput=new MenuInput("HR","บุคลากร","HR",groupId,"Link","departments","departments.read","users",1,true,0);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,linkInput with{RouteKey="https://evil.example"})).StatusCode);
        var link=await Read(await app.Send(app.Admin,path,linkInput));var linkId=link["id"]!.GetValue<string>();
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"{path}/{groupId}?version=1",method:HttpMethod.Delete)).StatusCode);
        var (_,viewer)=await app.AddUser("viewer");using(viewer){var visible=await Read(await viewer.GetAsync(path+"/effective"));Assert.Empty(visible["items"]!.AsArray());Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync("/api/hr/masters/departments")).StatusCode);}
        await Read(await app.Send(app.Admin,path+"/"+groupId,groupInput with{Version=1,Enabled=false},HttpMethod.Put));
        var hidden=await Read(await app.Admin.GetAsync(path+"/effective"));Assert.Empty(hidden["items"]!.AsArray());
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"{path}/{linkId}?version=1",method:HttpMethod.Delete)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,(await app.Send(app.Admin,$"{path}/{groupId}?version=2",method:HttpMethod.Delete)).StatusCode);
        var empty=await Read(await app.Admin.GetAsync(path+"/effective"));Assert.True(empty["configured"]!.GetValue<bool>());Assert.Empty(empty["items"]!.AsArray());
    }
    [Fact]
    public void Shift_and_public_links_reject_unsafe_or_impossible_values()
    {
        Assert.True(MasterValidation.Shift("22:00","06:00",60));Assert.False(MasterValidation.Shift("08:00","08:00",0));Assert.False(MasterValidation.Shift("08:00","09:00",60));
        Assert.False(MasterValidation.SafeUrl("javascript:alert(1)"));Assert.False(MasterValidation.SafeUrl("https://user:secret@example.com"));Assert.True(MasterValidation.SafeUrl("https://example.com/banner"));
    }
    [DatabaseFact]
    public async Task Branch_profile_versions_and_closure_guards_preserve_references()
    {
        await using var app=await SecurityApp.Create();
        var profile=await Read(await app.Admin.GetAsync("/api/company/profile"));
        var update=new CompanyProfileInput("Updated","","","Synthetic","08:00–17:00","",profile["version"]!.GetValue<int>());
        await Read(await app.Send(app.Admin,"/api/company/profile",update,HttpMethod.Put));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/company/profile",update,HttpMethod.Put)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/company/branches/"+app.BranchId,new BranchUpdateInput("HQ",false,1),HttpMethod.Put)).StatusCode);
        var branch=await Read(await app.Send(app.Admin,"/api/company/branches",new{code="EMPTY",name="Empty branch"}));var id=branch["id"]!.GetValue<string>();
        await Read(await app.Send(app.Admin,"/api/company/branches/"+id,new BranchUpdateInput("Empty branch",false,1),HttpMethod.Put));
        var (_,viewer)=await app.AddUser("profileviewer");using(viewer){Assert.Equal(HttpStatusCode.Forbidden,(await viewer.GetAsync("/api/company/profile")).StatusCode);}
    }
}
