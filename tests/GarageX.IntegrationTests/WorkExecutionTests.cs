using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Hr;
using GarageX.Api.Modules.Inventory;
using GarageX.Api.Modules.WorkOrders;
using GarageX.Api.Modules.WorkOrders.Execution;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;
public sealed partial class IntakeTests
{
    private static async Task<(RepairOrder Order,Guid Employee,Guid Warehouse,Guid Item,HttpClient Manager)> ExecutionFixture(SecurityApp app)
    {
        var fixture=await Setup(app);var vehicle=await Register(app,fixture.Vehicle);
        var order=await Order(await app.Send(app.Admin,"/api/workorders",Draft(vehicle,fixture.Vehicle.CustomerId,fixture.Service)));
        order=await Order(await app.Send(app.Admin,$"/api/workorders/{order.Id}/receive",new ReceiveInput(Guid.NewGuid(),order.Version)));
        var estimateResult=await app.Send(app.Admin,$"/api/workorders/{order.Id}/estimates",new EstimateInput(Guid.NewGuid(),order.Version,"THB","Sample scope",[new(fixture.Service,1,100)]));Assert.Equal(HttpStatusCode.OK,estimateResult.StatusCode);
        Guid estimate,line;await using(var db=app.Context()){estimate=(await db.Set<EstimateDraft>().SingleAsync()).Id;line=(await db.Set<EstimateDraftLine>().SingleAsync()).Id;order=await db.Set<RepairOrder>().SingleAsync();}
        var evidence=await app.Send(app.Admin,$"/api/workorders/{order.Id}/estimates/{estimate}/customer-evidence",new AcceptanceEvidenceInput(Guid.NewGuid(),order.Version,[line],"Sample customer","Sample authority","SignedDocument","Sample signed scope",app.Clock.GetUtcNow().ToString("O")));Assert.Equal(HttpStatusCode.OK,evidence.StatusCode);
        var (manager,client)=await app.AddUser("execution-manager");
        await using(var db=app.Context())
        {
            var role=new CustomRole{CompanyId=app.CompanyId,Code="EXECUTION",Name="Test execution manager"};db.Add(role);
            foreach(var grant in Permissions.Codes.Where(x=>x.StartsWith("workorders.")))db.Add(new RolePermission{RoleId=role.Id,Permission=grant});
            db.Add(new UserCustomRole{CompanyId=app.CompanyId,BranchId=app.BranchId,UserId=manager.Id,RoleId=role.Id});
            var employee=new Employee{CompanyId=app.CompanyId,Code="TECH",Name="Test technician",UserId=app.AdminId,PrimaryBranchId=app.BranchId,EmploymentType="Hourly"};
            var unit=new UnitOfMeasure{CompanyId=app.CompanyId,Code="EA",Name="Each",DecimalPlaces=0};var item=new Item{CompanyId=app.CompanyId,Code="TRIAL",Name="Trial part",BaseUnitId=unit.Id,TrackingMode="None",QuantityScale=0};
            var warehouse=new Warehouse{CompanyId=app.CompanyId,BranchId=app.BranchId,Code="TEST",Name="Test warehouse"};db.AddRange(employee,unit,item,warehouse);await db.SaveChangesAsync();
            return(await db.Set<RepairOrder>().SingleAsync(),employee.Id,warehouse.Id,item.Id,client);
        }
    }
    private static async Task<ExecutionCommand> Cmd(SecurityApp app,Guid order,string action,Guid? target=null)
    {
        await using var db=app.Context();var version=await db.Set<RepairOrder>().Where(x=>x.Id==order).Select(x=>x.Version).SingleAsync();
        return new(Guid.NewGuid(),version,action,"Synthetic test evidence",TargetId:target,Evidence:"Every mandatory sample check completed",PolicyReference:"TEST-v1",Checklist:"Safety inspection\nRoad test",WarrantyDays:30,WarrantyDistance:1000,WarrantyTerms:"Sample original repair only; no automatic extension",HourlyCost:60,From:app.Clock.GetUtcNow().AddMinutes(-10),To:app.Clock.GetUtcNow().AddDays(1),Checks:[new("Safety inspection",true,"Checked"),new("Road test",true,"Checked")]);
    }
    private static async Task<ExecutionEvent> Ok(SecurityApp app,HttpClient client,Guid order,ExecutionCommand command)
    {
        var response=await app.Send(client,$"/api/workorders/{order}/execution/commands",command);
        Assert.True(response.StatusCode==HttpStatusCode.OK,await response.Content.ReadAsStringAsync());return (await response.Content.ReadFromJsonAsync<ExecutionEvent>())!;
    }
    [DatabaseFact]
    public async Task Execution_parts_qc_delivery_close_and_warranty_are_durable_and_guarded()
    {
        await using var app=await SecurityApp.Create();var f=await ExecutionFixture(app);using var manager=f.Manager;var id=f.Order.Id;
        var partsResponse=await app.Send(app.Admin,$"/api/workorders/{id}/parts-requests",new PartsRequestInput(Guid.NewGuid(),f.Order.Version,f.Item,5,"Sample request"));Assert.Equal(HttpStatusCode.OK,partsResponse.StatusCode);var requestId=(await partsResponse.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var submit=await Cmd(app,id,"Submit");await Ok(app,app.Admin,id,submit);
        var approval=await Cmd(app,id,"Approve");Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",approval)).StatusCode);await Ok(app,manager,id,approval);
        Guid task;await using(var db=app.Context())task=(await db.Set<ExecutionTask>().SingleAsync()).Id;
        var assign=await Ok(app,manager,id,(await Cmd(app,id,"Assign",task)) with{EmployeeId=f.Employee,Flag=true});
        await Ok(app,app.Admin,id,await Cmd(app,id,"Accept",assign.ResultId));
        var start=await Ok(app,app.Admin,id,await Cmd(app,id,"Start",assign.ResultId));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Start",assign.ResultId))).StatusCode);
        app.Clock.Advance(TimeSpan.FromMinutes(1));await Ok(app,app.Admin,id,await Cmd(app,id,"Stop",start.ResultId));
        var link=await Ok(app,manager,id,(await Cmd(app,id,"LinkPart",task)) with{RelatedId=requestId,WarehouseId=f.Warehouse});var part=link.ResultId!.Value;
        await Ok(app,app.Admin,id,(await Cmd(app,id,"Supply",part)) with{Quantity=10,Amount=10});
        await Ok(app,app.Admin,id,(await Cmd(app,id,"Reserve",part)) with{Quantity=5});
        var issueCommand=(await Cmd(app,id,"Issue",part)) with{Quantity=3};
        var duplicate=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",issueCommand)));
        foreach(var r in duplicate)Assert.Equal(HttpStatusCode.OK,r.StatusCode);
        var issue=(await duplicate[0].Content.ReadFromJsonAsync<ExecutionEvent>())!;
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",issueCommand with{Quantity=2})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"Issue",part)) with{Quantity=3})).StatusCode);
        var competing=(await Cmd(app,id,"Issue",part)) with{Quantity=2};
        var race=await Task.WhenAll(app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",competing),app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",competing with{RequestId=Guid.NewGuid()}));
        Assert.Single(race,x=>x.StatusCode==HttpStatusCode.OK);Assert.Single(race,x=>x.StatusCode==HttpStatusCode.Conflict);
        var second=(await race.Single(x=>x.IsSuccessStatusCode).Content.ReadFromJsonAsync<ExecutionEvent>())!;
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Cancel"))).StatusCode);
        await Ok(app,app.Admin,id,(await Cmd(app,id,"Use",part)) with{RelatedId=issue.ResultId,Quantity=3});
        var pending=await Ok(app,app.Admin,id,(await Cmd(app,id,"Return",part)) with{RelatedId=second.ResultId,Quantity=1});
        await Ok(app,app.Admin,id,(await Cmd(app,id,"AcceptReturn",part)) with{RelatedId=pending.ResultId,Quantity=1,Flag=true});
        await Ok(app,app.Admin,id,await Cmd(app,id,"Complete",task));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"QC",task)) with{Flag=true,Checks=null})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"QC",task)) with{Flag=true})).StatusCode);
        await Ok(app,manager,id,(await Cmd(app,id,"QC",task)) with{Flag=true});
        await Ok(app,manager,id,await Cmd(app,id,"Rework",task));
        await Ok(app,app.Admin,id,await Cmd(app,id,"Complete",task));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"Deliver")) with{Quantity=101})).StatusCode);
        await Ok(app,manager,id,(await Cmd(app,id,"QC",task)) with{Flag=true});
        await Ok(app,manager,id,(await Cmd(app,id,"Clearance")) with{Quantity=1,Amount=100,From=app.Clock.GetUtcNow().AddDays(10)});
        await Ok(app,manager,id,(await Cmd(app,id,"Deliver")) with{Quantity=101,PolicyReference="Sample recipient"});
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Close"))).StatusCode);
        pending=await Ok(app,app.Admin,id,(await Cmd(app,id,"Return",part)) with{RelatedId=second.ResultId,Quantity=1});
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"ReviewCost"))).StatusCode);
        await Ok(app,app.Admin,id,(await Cmd(app,id,"AcceptReturn",part)) with{RelatedId=pending.ResultId,Quantity=1,Flag=true});
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"Return",part)) with{RelatedId=second.ResultId,Quantity=1})).StatusCode);
        await Ok(app,manager,id,await Cmd(app,id,"ReviewCost"));await Ok(app,manager,id,await Cmd(app,id,"Close"));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Rework",task))).StatusCode);
        var warranty=await Ok(app,manager,id,(await Cmd(app,id,"Warranty",task)) with{Quantity=200,PolicyReference="Business"});
        await using(var db=app.Context())
        {
            var execution=await db.Set<WorkExecution>().SingleAsync();Assert.Equal("Closed",execution.State);Assert.Equal(100,execution.Outstanding);Assert.Equal(31,execution.ReviewedCost);
            Assert.Equal(7,(await db.Set<WorkOrderTrialStock>().SingleAsync()).OnHand);Assert.Equal(2,await db.Set<WorkOrderTrialMovement>().CountAsync(x=>x.Kind=="Issue"));
            Assert.Equal(2,await db.Set<QualityAttempt>().CountAsync());Assert.Equal("Draft",(await db.Set<RepairOrder>().SingleAsync(x=>x.Id==warranty.ResultId)).Status);
            Assert.Equal(1,await db.Set<WorkInterval>().CountAsync());Assert.Single(await db.Set<WarrantyCase>().ToArrayAsync());
        }
    }
    [DatabaseFact]
    public async Task Execution_rejects_unauthorized_scope_stale_and_changed_replays()
    {
        await using var app=await SecurityApp.Create();var f=await ExecutionFixture(app);using var manager=f.Manager;var id=f.Order.Id;var command=await Cmd(app,id,"Submit");
        await using(var db=app.Context()){(await db.Set<EstimateDraft>().SingleAsync()).Currency="USD";await db.SaveChangesAsync();}
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",command)).StatusCode);
        await using(var db=app.Context()){Assert.Empty(await db.Set<WorkExecution>().ToArrayAsync());(await db.Set<EstimateDraft>().SingleAsync()).Currency="THB";await db.SaveChangesAsync();}
        var (_,viewer)=await app.AddUser("execution-viewer");using(viewer){Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,$"/api/workorders/{id}/execution/commands",command)).StatusCode);Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync($"/api/workorders/{id}/execution")).StatusCode);}
        using(var anonymous=app.Client())Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync($"/api/workorders/{id}/execution")).StatusCode);
        await Ok(app,app.Admin,id,command);await Ok(app,app.Admin,id,command);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",command with{Reason="changed"})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",command with{RequestId=Guid.NewGuid(),Action="Approve"})).StatusCode);
        Guid branch;await using(var db=app.Context()){var other=new BranchRecord{CompanyId=app.CompanyId,Code="OTHER",Name="Other"};db.Add(other);await db.SaveChangesAsync();branch=other.Id;Assert.Single(await db.Set<ExecutionEvent>().ToArrayAsync());}
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",branch.ToString());
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync($"/api/workorders/{id}/execution")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",command)).StatusCode);
    }
    [DatabaseFact]
    public async Task Execution_reassignment_preserves_original_time_and_failed_qc_history()
    {
        await using var app=await SecurityApp.Create();var f=await ExecutionFixture(app);using var manager=f.Manager;var id=f.Order.Id;
        var (inspector,qc)=await app.AddUser("inspector");
        await Ok(app,app.Admin,id,await Cmd(app,id,"Submit"));await Ok(app,manager,id,await Cmd(app,id,"Approve"));
        Guid task;await using(var db=app.Context())task=(await db.Set<ExecutionTask>().SingleAsync()).Id;
        var original=await Ok(app,manager,id,(await Cmd(app,id,"Assign",task)) with{EmployeeId=f.Employee,Flag=true});
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Start",original.ResultId))).StatusCode);
        await Ok(app,app.Admin,id,await Cmd(app,id,"Accept",original.ResultId));var timer=await Ok(app,app.Admin,id,await Cmd(app,id,"Start",original.ResultId));
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Unassign",original.ResultId))).StatusCode);
        app.Clock.Advance(TimeSpan.FromMinutes(1));await Ok(app,app.Admin,id,await Cmd(app,id,"Stop",timer.ResultId));
        await Ok(app,manager,id,await Cmd(app,id,"Unassign",original.ResultId));
        Guid employee,managerId;
        await using(var db=app.Context()){managerId=(await db.Set<AppUser>().SingleAsync(x=>x.UserName=="execution-manager")).Id;var e=new Employee{CompanyId=app.CompanyId,PrimaryBranchId=app.BranchId,UserId=managerId,Code="TECH2",Name="Replacement",EmploymentType="Hourly"};db.Add(e);await db.SaveChangesAsync();employee=e.Id;}
        var next=await Ok(app,manager,id,(await Cmd(app,id,"Assign",task)) with{EmployeeId=employee,Flag=true});await Ok(app,manager,id,await Cmd(app,id,"Accept",next.ResultId));
        timer=await Ok(app,manager,id,await Cmd(app,id,"Start",next.ResultId));app.Clock.Advance(TimeSpan.FromMinutes(1));await Ok(app,manager,id,await Cmd(app,id,"Stop",timer.ResultId));await Ok(app,manager,id,await Cmd(app,id,"Complete",task));
        using(qc)
        {
            await using(var db=app.Context()){var r=new CustomRole{CompanyId=app.CompanyId,Code="QC",Name="QC"};db.Add(r);db.Add(new RolePermission{RoleId=r.Id,Permission="workorders.qc"});db.Add(new UserCustomRole{CompanyId=app.CompanyId,BranchId=app.BranchId,UserId=inspector.Id,RoleId=r.Id});await db.SaveChangesAsync();}
            await Ok(app,qc,id,(await Cmd(app,id,"QC",task)) with{Flag=false,RelatedId=managerId,Checks=[new("Safety inspection",false,"Safety defect"),new("Road test",true,"Checked")]});
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",await Cmd(app,id,"Complete",task))).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await app.Send(manager,$"/api/workorders/{id}/execution/commands",(await Cmd(app,id,"Deliver")) with{Quantity=100})).StatusCode);
            timer=await Ok(app,manager,id,await Cmd(app,id,"Start",next.ResultId));await Ok(app,manager,id,await Cmd(app,id,"Stop",timer.ResultId));await Ok(app,manager,id,await Cmd(app,id,"Complete",task));await Ok(app,qc,id,(await Cmd(app,id,"QC",task)) with{Flag=true});
        }
        await using(var db=app.Context()){var logs=await db.Set<WorkInterval>().ToListAsync();Assert.Equal(app.AdminId,logs.Single(x=>x.AssignmentId==original.ResultId).UserId);Assert.Equal(60,logs[0].HourlyCost);Assert.Equal(2,await db.Set<TechnicianAssignment>().CountAsync());Assert.Equal(2,await db.Set<QualityAttempt>().CountAsync());Assert.Equal("QCPassed",(await db.Set<WorkExecution>().SingleAsync()).State);}
    }
}



