// File role: Repair intake, estimate and customer evidence integration checks.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GarageX.Api.Modules.Crm;
using GarageX.Api.Modules.Service;
using GarageX.Api.Modules.WorkOrders;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Inventory;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;
public sealed partial class IntakeTests
{
    [DatabaseFact]
    public async Task Parts_request_is_scoped_replay_safe_and_does_not_issue_stock()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var vehicle=await Register(app,f.Vehicle);
        var order=await Order(await app.Send(app.Admin,"/api/workorders",Draft(vehicle,f.Vehicle.CustomerId,f.Service)));
        Guid itemId;
        await using(var db=app.Context())
        {
            var unit=new UnitOfMeasure{CompanyId=app.CompanyId,Code="EA",Name="Each",DecimalPlaces=0};
            var item=new Item{CompanyId=app.CompanyId,Code="PART",Name="Sample part",BaseUnitId=unit.Id,QuantityScale=0,TrackingMode="None"};
            db.AddRange(unit,item);await db.SaveChangesAsync();itemId=item.Id;
        }
        var path=$"/api/workorders/{order.Id}/parts-requests";
        var input=new PartsRequestInput(Guid.NewGuid(),order.Version,itemId,2,"Synthetic repair request");
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input)).StatusCode);
        order=await Order(await app.Send(app.Admin,$"/api/workorders/{order.Id}/receive",new ReceiveInput(Guid.NewGuid(),order.Version)));
        input=input with{Version=order.Version};
        var calls=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,path,input)));
        foreach(var response in calls)Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input with{Reason="Changed"})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input with{RequestId=Guid.NewGuid()})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{RequestId=Guid.NewGuid(),Version=3,Quantity=1.5m})).StatusCode);
        var (_,viewer)=await app.AddUser("parts-reader");using(viewer){Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync(path)).StatusCode);Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,path,input)).StatusCode);}
        await using(var db=app.Context())
        {
            Assert.Single(await db.Set<WorkOrderPartsRequest>().ToListAsync());
            Assert.Equal("Received",(await db.Set<RepairOrder>().SingleAsync()).Status);
            Assert.Equal(1,await db.Set<RepairEvent>().CountAsync(x=>x.Action=="PartsRequested"));
        }
        Guid otherBranch;await using(var db=app.Context()){var branch=new BranchRecord{CompanyId=app.CompanyId,Code="PARTS-B",Name="Other branch"};db.Add(branch);await db.SaveChangesAsync();otherBranch=branch.Id;}
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",otherBranch.ToString());
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,path,input)).StatusCode);
    }
    [DatabaseFact]
    public async Task Numbering_unit_conversion_and_separate_receipt_grant_work_with_closure_guards()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var v=await Register(app,f.Vehicle);
        var drafts=await Task.WhenAll(Enumerable.Range(0,3).Select(_=>app.Send(app.Admin,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service) with{Odometer=1,OdometerUnit="mile"})));
        var orders=new List<RepairOrder>();foreach(var r in drafts)orders.Add(await Order(r));Assert.Equal(3,orders.Select(x=>x.Number).Distinct().Count());
        var (user,receiver)=await app.AddUser("receiver");
        await using(var db=app.Context()){
            var role=new CustomRole{CompanyId=app.CompanyId,Code="RECEIVE",Name="Receive only"};db.Add(role);db.Add(new RolePermission{RoleId=role.Id,Permission="workorders.receive"});db.Add(new UserCustomRole{CompanyId=app.CompanyId,UserId=user.Id,BranchId=app.BranchId,RoleId=role.Id});await db.SaveChangesAsync();
        }
        using(receiver){var first=orders[0];Assert.Equal("Received",(await Order(await app.Send(receiver,$"/api/workorders/{first.Id}/receive",new ReceiveInput(Guid.NewGuid(),1)))).Status);Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(receiver,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service))).StatusCode);}
        var next=await Order(await app.Send(app.Admin,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service) with{Odometer=2}));
        Assert.Equal("Received",(await Order(await app.Send(app.Admin,$"/api/workorders/{next.Id}/receive",new ReceiveInput(Guid.NewGuid(),1)))).Status);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/crm/customers/"+f.Vehicle.CustomerId,new CustomerInput("C","Individual","Name","","","",false,1),HttpMethod.Put)).StatusCode);
        Guid branch;
        await using(var db=app.Context()){var b=new BranchRecord{CompanyId=app.CompanyId,Code="WORK",Name="Work branch"};branch=b.Id;db.Add(b);await db.SaveChangesAsync();}
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",branch.ToString());await Order(await app.Send(app.Admin,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service)));
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",app.BranchId.ToString());
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/company/branches/"+branch,new BranchUpdateInput("Work branch",false,1),HttpMethod.Put)).StatusCode);
    }
    [DatabaseFact]
    public async Task Estimate_drafts_are_versioned_scoped_immutable_and_do_not_authorize_work()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var vehicle=await Register(app,f.Vehicle);
        var order=await Order(await app.Send(app.Admin,"/api/workorders",Draft(vehicle,f.Vehicle.CustomerId,f.Service)));
        var path=$"/api/workorders/{order.Id}/estimates";
        var input=new EstimateInput(Guid.NewGuid(),1,"THB","Proposed inspection",[new(f.Service,2.1234m,800.1234m)]);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input)).StatusCode);
        order=await Order(await app.Send(app.Admin,$"/api/workorders/{order.Id}/receive",new ReceiveInput(Guid.NewGuid(),1)));
        input=input with{Version=order.Version};
        var results=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,path,input)));
        foreach(var r in results){Assert.Equal(HttpStatusCode.OK,r.StatusCode);using var doc=JsonDocument.Parse(await r.Content.ReadAsStringAsync());var e=doc.RootElement.GetProperty("estimate");Assert.Equal("1698.98202756",e.GetProperty("unroundedProposedSubtotal").GetString());Assert.False(e.GetProperty("canRequestCustomerApproval").GetBoolean());}
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input with{Reason="Changed payload"})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input with{RequestId=Guid.NewGuid()})).StatusCode);
        foreach(var bad in new[]{input with{RequestId=Guid.NewGuid(),Version=3,Lines=[new(f.Service,0,1)]},input with{RequestId=Guid.NewGuid(),Version=3,Lines=[new(f.Service,1,0)]},input with{RequestId=Guid.NewGuid(),Version=3,Lines=[new(Guid.NewGuid(),1,1)]}})
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,bad)).StatusCode);
        var (_,viewer)=await app.AddUser("quote-reader");using(viewer){Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync(path)).StatusCode);Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,path,input)).StatusCode);}
        Guid otherBranch;
        await using(var db=app.Context()){
            Assert.Single(await db.Set<EstimateDraft>().ToListAsync());Assert.Single(await db.Set<EstimateDraftLine>().ToListAsync());
            var job=await db.Set<RepairOrder>().SingleAsync();Assert.Equal("Received",job.Status);Assert.Equal(3,job.Version);
            var service=await db.Set<ServiceDefinition>().SingleAsync();service.Name="New catalog name";
            var b=new BranchRecord{CompanyId=app.CompanyId,Code="OTHER",Name="Other"};db.Add(b);otherBranch=b.Id;await db.SaveChangesAsync();
        }
        var second=await app.Send(app.Admin,path,input with{RequestId=Guid.NewGuid(),Version=3,Lines=[new(f.Service,1,null)]});Assert.Equal(HttpStatusCode.OK,second.StatusCode);
        using(var doc=JsonDocument.Parse(await second.Content.ReadAsStringAsync()))Assert.Equal(JsonValueKind.Null,doc.RootElement.GetProperty("estimate").GetProperty("unroundedProposedSubtotal").ValueKind);
        await using(var db=app.Context()){var first=await db.Set<EstimateDraft>().SingleAsync(x=>x.Revision==1);Assert.Equal("Inspection",(await db.Set<EstimateDraftLine>().SingleAsync(x=>x.EstimateId==first.Id)).Name);Assert.Equal(2,await db.Set<EstimateDraft>().CountAsync());}
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",otherBranch.ToString());
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync(path)).StatusCode);Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,path,input)).StatusCode);
        using var anonymous=app.Client();Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync(path)).StatusCode);
    }
    [DatabaseFact]
    public async Task Customer_evidence_is_scoped_revision_bound_idempotent_and_never_bypasses_policy()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var v=await Register(app,f.Vehicle);
        var order=await Order(await app.Send(app.Admin,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service)));
        await Order(await app.Send(app.Admin,$"/api/workorders/{order.Id}/receive",new ReceiveInput(Guid.NewGuid(),1)));
        var path=$"/api/workorders/{order.Id}/estimates";
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),2,"THB","Draft one",[new(f.Service,1,500)]))).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),3,"THB","Draft two",[new(f.Service,1,600)]))).StatusCode);
        Guid first,latest,line;
        await using(var db=app.Context()){first=(await db.Set<EstimateDraft>().SingleAsync(x=>x.Revision==1)).Id;latest=(await db.Set<EstimateDraft>().SingleAsync(x=>x.Revision==2)).Id;line=(await db.Set<EstimateDraftLine>().SingleAsync(x=>x.EstimateId==latest)).Id;}
        var input=new AcceptanceEvidenceInput(Guid.NewGuid(),4,[line],"Synthetic customer","Named customer reference","Message","Synthetic message 1",app.Clock.GetUtcNow().ToString("O"));
        var endpoint=path+"/"+latest+"/customer-evidence";
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path+"/"+first+"/customer-evidence",input)).StatusCode);
        foreach(var bad in new[]{input with{LineIds=[]},input with{LineIds=[Guid.NewGuid()]},input with{AcceptedAt=app.Clock.GetUtcNow().AddDays(1).ToString("O")},input with{AcceptedAt="2020-01-01T00:00:00Z"},input with{EvidenceReference=""}})
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,endpoint,bad)).StatusCode);
        var (_,viewer)=await app.AddUser("evidence-reader");using(viewer)Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,endpoint,input)).StatusCode);
        var result=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,endpoint,input)));
        foreach(var r in result){Assert.Equal(HttpStatusCode.OK,r.StatusCode);using var j=JsonDocument.Parse(await r.Content.ReadAsStringAsync());Assert.False(j.RootElement.GetProperty("canStartWork").GetBoolean());}
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,endpoint,input with{CustomerName="Replacement"})).StatusCode);
        var confirm=await app.Send(app.Admin,path+"/"+latest+"/confirm",new ConfirmEstimateInput(5));Assert.Equal(HttpStatusCode.Conflict,confirm.StatusCode);Assert.Contains("EST_COMMERCIAL_POLICY_PENDING",await confirm.Content.ReadAsStringAsync());
        Guid foreign;
        await using(var db=app.Context()){
            Assert.Single(await db.Set<CustomerAcceptanceEvidence>().ToListAsync());var j=await db.Set<RepairOrder>().SingleAsync();Assert.Equal("Received",j.Status);Assert.Equal(5,j.Version);
            var b=new BranchRecord{CompanyId=app.CompanyId,Code="FOREIGN",Name="Foreign"};db.Add(b);foreign=b.Id;await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),5,"THB","Additional scope needs new evidence",[new(f.Service,2,600)]))).StatusCode);
        await using(var db=app.Context()){Assert.Single(await db.Set<CustomerAcceptanceEvidence>().ToListAsync());Assert.Equal(latest,(await db.Set<CustomerAcceptanceEvidence>().SingleAsync()).EstimateId);}
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",foreign.ToString());
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,endpoint,input)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,path+"/"+latest+"/confirm",new ConfirmEstimateInput(6))).StatusCode);
    }
    [DatabaseFact]
    public async Task Readiness_tracks_latest_preparation_without_authorizing_work_or_mutating_history()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var v=await Register(app,f.Vehicle);
        var order=await Order(await app.Send(app.Admin,"/api/workorders",Draft(v,f.Vehicle.CustomerId,f.Service)));
        async Task<JsonElement> Read()
        {
            var response=await app.Admin.GetAsync($"/api/workorders/{order.Id}");Assert.Equal(HttpStatusCode.OK,response.StatusCode);
            using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync());return doc.RootElement.GetProperty("readiness").Clone();
        }
        var initial=await Read();Assert.Equal(9,initial.GetProperty("stages").GetArrayLength());Assert.Contains("WO_RECEIVE_FIRST",initial.ToString());Assert.Contains("WO_ESTIMATE_MISSING",initial.ToString());
        await Order(await app.Send(app.Admin,$"/api/workorders/{order.Id}/receive",new ReceiveInput(Guid.NewGuid(),1)));
        var path=$"/api/workorders/{order.Id}/estimates";
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),2,"THB","Unknown price",[new(f.Service,1,null)]))).StatusCode);
        var missing=await Read();Assert.Contains("WO_PRICE_MISSING",missing.ToString());Assert.DoesNotContain("WO_RECEIVE_FIRST",missing.ToString());
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),3,"THB","Proposed price",[new(f.Service,1,500)]))).StatusCode);
        var quoted=await Read();var estimate=quoted.GetProperty("estimateId").GetGuid();Assert.Equal(2,quoted.GetProperty("estimateRevision").GetInt32());Assert.DoesNotContain("WO_PRICE_MISSING",quoted.ToString());
        var confirm=await app.Send(app.Admin,path+"/"+estimate+"/confirm",new ConfirmEstimateInput(4));Assert.Equal(HttpStatusCode.Conflict,confirm.StatusCode);Assert.Contains("EST_EVIDENCE_REQUIRED",await confirm.Content.ReadAsStringAsync());
        Guid line;await using(var db=app.Context())line=(await db.Set<EstimateDraftLine>().SingleAsync(x=>x.EstimateId==estimate)).Id;
        var input=new AcceptanceEvidenceInput(Guid.NewGuid(),4,[line],"Synthetic customer","Authority reference","Message","Synthetic evidence",app.Clock.GetUtcNow().ToString("O"));
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path+"/"+estimate+"/customer-evidence",input)).StatusCode);
        var recorded=await Read();Assert.Contains("EvidenceRecorded",recorded.ToString());Assert.DoesNotContain("WO_EVIDENCE_MISSING",recorded.ToString());Assert.Contains("WO_APPROVAL_SNAPSHOT",recorded.ToString());
        Assert.Equal(1,recorded.GetProperty("estimateLineCount").GetInt32());Assert.Equal(1,recorded.GetProperty("evidenceSelectedLineCount").GetInt32());
        Assert.Contains("InternalApproval",recorded.ToString());Assert.Contains("WO_START_AUTHORIZATION_ENGINE",recorded.ToString());
        var billing=await app.Admin.GetAsync("/api/billing/readiness");Assert.Equal(HttpStatusCode.OK,billing.StatusCode);var billingJson=await billing.Content.ReadFromJsonAsync<JsonElement>();var billingItem=Assert.Single(billingJson.GetProperty("items").EnumerateArray());Assert.Equal(order.Code,billingItem.GetProperty("workOrderCode").GetString());Assert.False(billingItem.GetProperty("canIssue").GetBoolean());Assert.Contains("TAX_POLICY_NOT_PUBLISHED",billingItem.GetProperty("blockers").ToString());
        var flow=billingJson.GetProperty("flow").EnumerateArray().ToArray();Assert.Equal(6,flow.Length);
        Assert.Equal("PAYMENT",flow[1].GetProperty("code").GetString());Assert.Contains("PAYMENT_IDEMPOTENCY_NOT_IMPLEMENTED",flow[1].GetProperty("blockers").ToString());
        Assert.Equal("POS_FULFILLMENT",flow[5].GetProperty("code").GetString());Assert.Contains("STOCK_ISSUE_NOT_IMPLEMENTED",flow[5].GetProperty("blockers").ToString());
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,new EstimateInput(Guid.NewGuid(),5,"THB","New scope",[new(f.Service,2,500)]))).StatusCode);
        var revised=await Read();Assert.Contains("WO_EVIDENCE_MISSING",revised.ToString());Assert.Equal(6,revised.GetProperty("orderVersion").GetInt32());Assert.Equal(JsonValueKind.Null,revised.GetProperty("evidenceSelectedLineCount").ValueKind);
        billing=await app.Admin.GetAsync("/api/billing/readiness");billingJson=await billing.Content.ReadFromJsonAsync<JsonElement>();Assert.Empty(billingJson.GetProperty("items").EnumerateArray());
        var stale=await app.Send(app.Admin,path+"/"+estimate+"/confirm",new ConfirmEstimateInput(6));Assert.Equal(HttpStatusCode.Conflict,stale.StatusCode);Assert.Contains("EST_REVISION_STALE",await stale.Content.ReadAsStringAsync());
        var (_,viewer)=await app.AddUser("readiness-reader");using(viewer)Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync($"/api/workorders/{order.Id}")).StatusCode);
        await using(var db=app.Context()){Assert.Equal(6,await db.Set<RepairEvent>().CountAsync());Assert.Equal("Received",(await db.Set<RepairOrder>().SingleAsync()).Status);}
    }
    private static async Task<(VehicleInput Vehicle,Guid Service)> Setup(SecurityApp app)
    {
        await using var db=app.Context();
        var c=new Customer{CompanyId=app.CompanyId,Code="C",Name="Original customer",CustomerType="Individual"};
        var brand=new VehicleBrand{CompanyId=app.CompanyId,Code="BRAND",Name="Brand"};
        var model=new VehicleModel{CompanyId=app.CompanyId,Code="MODEL",Name="Model",BrandId=brand.Id};
        var type=new VehicleType{CompanyId=app.CompanyId,Code="CAR",Name="Car"};
        var energy=new EnergyType{CompanyId=app.CompanyId,Code="EV",Name="Electric"};
        var service=new ServiceDefinition{CompanyId=app.CompanyId,Code="CHECK",Name="Inspection",UnitCode="JOB",StandardHours=1,Enabled=true};
        db.AddRange(c,brand,model,type,energy,service);await db.SaveChangesAsync();
        return(new(c.Id,model.Id,type.Id,energy.Id,"TESTVIN0000000001","กข1234","กรุงเทพมหานคร"),service.Id);
    }
    private static async Task<Guid> Register(SecurityApp app,VehicleInput input)
    {
        var r=await app.Send(app.Admin,"/api/crm/vehicles",input);Assert.Equal(HttpStatusCode.Created,r.StatusCode);
        return (await r.Content.ReadFromJsonAsync<Vehicle>())!.Id;
    }
    private static RepairInput Draft(Guid v,Guid c,Guid service)=>new(Guid.NewGuid(),v,c,"Noise","Scratch",100,"km","",[service],0);
    private static async Task<RepairOrder> Order(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());return json.RootElement.GetProperty("order").Deserialize<RepairOrder>(new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
    [DatabaseFact]
    public async Task Vehicle_identity_requires_real_identifiers_and_concurrent_duplicates_are_rejected()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);
        foreach(var invalid in new[]{f.Vehicle with{Vin=null,Plate=null,Province=null},f.Vehicle with{Vin="UNKNOWN"},f.Vehicle with{Plate=null},f.Vehicle with{ModelId=Guid.NewGuid()}})
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,"/api/crm/vehicles",invalid)).StatusCode);
        var results=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,"/api/crm/vehicles",f.Vehicle)));
        Assert.Single(results,x=>x.StatusCode==HttpStatusCode.Created);Assert.Single(results,x=>x.StatusCode==HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/crm/vehicles",f.Vehicle with{Vin=" testvin0000000001 ",Plate="ZZ",Province="Other"})).StatusCode);
        await Register(app,f.Vehicle with{Vin=null,Plate="NO-VIN"});
        var (_,viewer)=await app.AddUser("reader");using(viewer){Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,"/api/crm/vehicles",f.Vehicle)).StatusCode);}
    }
    [DatabaseFact]
    public async Task Intake_replay_snapshot_version_guards_and_mileage_are_enforced()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var v=await Register(app,f.Vehicle);var input=Draft(v,f.Vehicle.CustomerId,f.Service);
        var j=await Order(await app.Send(app.Admin,"/api/workorders",input));
        Assert.Equal(j.Id,(await Order(await app.Send(app.Admin,"/api/workorders",input))).Id);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/workorders",input with{Complaint="different"})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/workorders/"+j.Id,input,HttpMethod.Put)).StatusCode);
        var key=Guid.NewGuid();var receive=new ReceiveInput(key,j.Version);
        var received=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,$"/api/workorders/{j.Id}/receive",receive)));
        foreach(var r in received)Assert.Equal("Received",(await Order(r)).Status);
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,"/api/workorders/"+j.Id,input with{Version=2},HttpMethod.Put)).StatusCode);
        await using(var db=app.Context()){
            var c=await db.Set<Customer>().SingleAsync(x=>x.Id==f.Vehicle.CustomerId);c.Name="Changed";var s=await db.Set<ServiceDefinition>().SingleAsync(x=>x.Id==f.Service);s.Name="Changed service";await db.SaveChangesAsync();
            Assert.Equal(2,await db.Set<RepairEvent>().CountAsync(x=>x.OrderId==j.Id));
            Assert.Equal("Original customer",(await db.Set<RepairOrder>().SingleAsync()).CustomerName);
            Assert.Equal("Inspection",(await db.Set<RepairRequestLine>().SingleAsync()).Name);
        }
        var second=input with{RequestId=Guid.NewGuid(),Odometer=10};var next=await Order(await app.Send(app.Admin,"/api/workorders",second));
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,$"/api/workorders/{next.Id}/receive",new ReceiveInput(Guid.NewGuid(),1))).StatusCode);
        next=await Order(await app.Send(app.Admin,"/api/workorders/"+next.Id,second with{MileageReason="Meter replaced",Version=1},HttpMethod.Put));
        Assert.Equal("Received",(await Order(await app.Send(app.Admin,$"/api/workorders/{next.Id}/receive",new ReceiveInput(Guid.NewGuid(),next.Version)))).Status);
        var empty=await Order(await app.Send(app.Admin,"/api/workorders",input with{RequestId=Guid.NewGuid(),Complaint="",Odometer=null}));
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,$"/api/workorders/{empty.Id}/receive",new ReceiveInput(Guid.NewGuid(),1))).StatusCode);
    }
    [DatabaseFact]
    public async Task Intake_is_branch_scoped_and_rechecks_service_and_receiver_permission()
    {
        await using var app=await SecurityApp.Create();var f=await Setup(app);var v=await Register(app,f.Vehicle);var input=Draft(v,f.Vehicle.CustomerId,f.Service);
        var j=await Order(await app.Send(app.Admin,"/api/workorders",input));var (_,reader)=await app.AddUser("reader");
        using(reader){Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(reader,"/api/workorders",input)).StatusCode);Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(reader,$"/api/workorders/{j.Id}/receive",new ReceiveInput(Guid.NewGuid(),1))).StatusCode);}
        await using(var db=app.Context()){
            var other=new BranchRecord{CompanyId=app.CompanyId,Code="OTHER",Name="Other"};db.Add(other);var s=await db.Set<ServiceDefinition>().SingleAsync(x=>x.Id==f.Service);s.Enabled=false;await db.SaveChangesAsync();
            app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",other.Id.ToString());
        }
        Assert.Equal(HttpStatusCode.NotFound,(await app.Admin.GetAsync("/api/workorders/"+j.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await app.Send(app.Admin,$"/api/workorders/{j.Id}/receive",new ReceiveInput(Guid.NewGuid(),1))).StatusCode);
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",app.BranchId.ToString());
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,$"/api/workorders/{j.Id}/receive",new ReceiveInput(Guid.NewGuid(),1))).StatusCode);
        await using(var db=app.Context()){Assert.Equal("Draft",(await db.Set<RepairOrder>().SingleAsync()).Status);Assert.Single(await db.Set<RepairEvent>().ToListAsync());}
    }
}

