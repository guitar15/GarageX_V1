using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Hr;
using GarageX.Api.Modules.Inventory;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders.Execution;

public static class ExecutionService
{
    private static void Need(bool valid,string code="WO_EXECUTION_BLOCKED") { if(!valid)throw new ApiError(409,code); }
    private static bool Text(string? value,int max=2000)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=max;
    public static string Permission(string action)=>action switch
    {
        "Approve" or "LinkPart" or "CancelPart" or "Waste"=>"workorders.approveExecution",
        "Assign" or "Unassign"=>"workorders.assign",
        "QC"=>"workorders.qc",
        "Clearance" or "Deliver"=>"workorders.deliver",
        "ReviewCost" or "Close" or "Cancel" or "Warranty"=>"workorders.close",
        "Supply" or "Reserve" or "Release" or "Issue" or "AcceptReturn"=>"workorders.trialStock",
        _=>"workorders.execute"
    };
    public static async Task<IResult> Execute(Guid id,ExecutionCommand command,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)
    {
        await using var tx=await db.Database.BeginTransactionAsync(http.RequestAborted);await scopes.LockCompany(http);
        var scope=await scopes.Require(http,permission:Permission(command.Action));
        var order=await db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId);
        if(order is null)return Results.NotFound();
        if(command.RequestId==Guid.Empty||!Text(command.Reason,1000)||command.Evidence is null||command.Evidence.Length>2000||command.Quantity<0||command.Quantity>1000000||command.Amount<0||command.Amount>1000000||decimal.Round(command.Amount,4)!=command.Amount)return ApiError.Result(400,"VALIDATION_FAILED");
        var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(command))));
        var replay=await db.Set<ExecutionEvent>().SingleOrDefaultAsync(x=>x.OrderId==id&&x.RequestId==command.RequestId);
        if(replay is not null)return replay.Hash==hash?Results.Ok(replay):ApiError.Result(409,"REQUEST_CONFLICT");
        Need(order.Version==command.Version,"WORKORDER_LOCKED");Need(order.Status=="Received","WO_RECEIVE_FIRST");
        var execution=await db.Set<WorkExecution>().SingleOrDefaultAsync(x=>x.OrderId==id);
        var before=execution?.State??"NotSubmitted";
        Guid? result=null;
        if(command.Action=="Submit")
        {
            Need(execution is null);
            var checks=command.Checklist?.Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)??[];
            Need(checks.Length is >0 and <=30&&checks.Distinct().Count()==checks.Length&&checks.All(x=>x.Length<=160),"WO_CHECKLIST_INCOMPLETE");
            Need(Text(command.PolicyReference,150)&&Text(command.Checklist)&&Text(command.WarrantyTerms)&&command.WarrantyDays is >=0 and <=3650&&command.WarrantyDistance>=0&&command.WarrantyDistance<=1000000&&decimal.Round(command.WarrantyDistance,1)==command.WarrantyDistance&&command.HourlyCost>=0&&command.HourlyCost<=1000000&&decimal.Round(command.HourlyCost,4)==command.HourlyCost&&command.From.HasValue&&command.To.HasValue&&command.From.Value<=sessions.Now&&command.To.Value>sessions.Now,"WO_POLICY_INVALID");
            var estimate=await db.Set<EstimateDraft>().Where(x=>x.OrderId==id).OrderByDescending(x=>x.Revision).FirstOrDefaultAsync();
            Need(estimate is null||estimate.Currency=="THB","WO_SAMPLE_CURRENCY_REQUIRED");
            var evidence=estimate is null?null:await db.Set<CustomerAcceptanceEvidence>().SingleOrDefaultAsync(x=>x.EstimateId==estimate.Id);
            Need(evidence is not null,"WO_EVIDENCE_MISSING");
            var selected=JsonSerializer.Deserialize<Guid[]>(evidence!.SelectedLineIds)!;
            var lines=await db.Set<EstimateDraftLine>().Where(x=>x.EstimateId==estimate!.Id&&selected.Contains(x.Id)).ToArrayAsync();Need(lines.Length>0&&lines.Length==selected.Length);
            execution=new(){OrderId=id,EstimateId=estimate!.Id,SubmittedBy=scope.User.Id,PolicyReference="SAMPLE: "+command.PolicyReference,EffectiveFromUtc=command.From!.Value.UtcDateTime,EffectiveToUtc=command.To!.Value.UtcDateTime,Checklist=string.Join("\n",checks),WarrantyDays=command.WarrantyDays,WarrantyDistance=command.WarrantyDistance,WarrantyTerms=command.WarrantyTerms,HourlyCost=command.HourlyCost};db.Add(execution);
            foreach(var line in lines)db.Add(new ExecutionTask{OrderId=id,EstimateLineId=line.Id,Name=line.Name});
        }
        else
        {
            Need(execution is not null);var e=execution!;
            Need(e.State is not("Closed" or "Cancelled")||command.Action=="Warranty","WO_EXECUTION_LOCKED");
            var tasks=await db.Set<ExecutionTask>().Where(x=>x.OrderId==id).ToListAsync();
            var taskIds=tasks.Select(x=>x.Id).ToArray();
            var assignments=await db.Set<TechnicianAssignment>().Where(x=>taskIds.Contains(x.TaskId)).ToListAsync();
            var assignmentIds=assignments.Select(x=>x.Id).ToArray();
            var intervals=await db.Set<WorkInterval>().Where(x=>assignmentIds.Contains(x.AssignmentId)).ToListAsync();
            var task=tasks.SingleOrDefault(x=>x.Id==command.TargetId);
            var assignment=assignments.SingleOrDefault(x=>x.Id==command.TargetId);
            bool Editable()=>e.State is "Approved" or "InProgress" or "AwaitingQC" or "QCPassed" or "QCFailed";
            void Invalidate(ExecutionTask t){t.Revision++;t.Complete=false;e.State="InProgress";e.ReviewedCost=null;}
            switch(command.Action)
            {
                case "Approve":
                    Need(e.State=="PendingApproval"&&e.SubmittedBy!=scope.User.Id,"WO_SEPARATE_APPROVER");Need(sessions.Now>=e.EffectiveFromUtc&&sessions.Now<e.EffectiveToUtc,"WO_POLICY_INVALID");e.ApprovedBy=scope.User.Id;e.State="Approved";break;
                case "Assign":
                    Need(Editable()&&task is not null&&command.From.HasValue&&command.To.HasValue&&command.From<command.To&&Text(command.Evidence));
                    var employee=await WorkOrderWorkforce.RequireTechnician(db,scope,command.EmployeeId);
                    Need(!assignments.Any(x=>x.TaskId==task!.Id&&x.Active&&(x.UserId==employee.UserId||command.Flag&&x.Primary)),"WO_ASSIGNMENT_CONFLICT");
                    Need(!await db.Set<TechnicianAssignment>().AnyAsync(x=>x.UserId==employee.UserId&&x.Active&&x.FromUtc<command.To!.Value.UtcDateTime&&x.ToUtc>command.From!.Value.UtcDateTime),"WO_ASSIGNMENT_CONFLICT");
                    var added=new TechnicianAssignment{TaskId=task!.Id,EmployeeId=employee.Id,UserId=employee.UserId!.Value,Name=employee.Name,Primary=command.Flag,FromUtc=command.From!.Value.UtcDateTime,ToUtc=command.To!.Value.UtcDateTime,QualificationEvidence=command.Evidence};db.Add(added);result=added.Id;break;
                case "Unassign":
                    Need(Editable()&&assignment is {Active:true});Need(!intervals.Any(x=>x.AssignmentId==assignment!.Id&&x.EndUtc==null),"WO_TIME_OPEN");assignment!.Active=false;break;
                case "Accept":
                    Need(Editable()&&assignment is {Active:true}&&assignment.UserId==scope.User.Id&&assignment.AcceptedUtc==null);await WorkOrderWorkforce.RequireTechnician(db,scope,assignment!.EmployeeId);assignment.AcceptedUtc=sessions.Now;break;
                case "Start":
                    Need(Editable()&&assignment is {Active:true,AcceptedUtc:not null}&&assignment.UserId==scope.User.Id);
                    await WorkOrderWorkforce.RequireTechnician(db,scope,assignment!.EmployeeId);
                    task=tasks.Single(x=>x.Id==assignment!.TaskId);Need(!task.Complete&&assignments.Any(x=>x.TaskId==task.Id&&x.Active&&x.Primary&&x.AcceptedUtc!=null));
                    Need(sessions.Now>=assignment!.FromUtc&&sessions.Now<assignment.ToUtc,"WO_SCHEDULE_INVALID");
                    Need(!await db.Set<WorkInterval>().AnyAsync(x=>x.UserId==scope.User.Id&&x.EndUtc==null),"WO_TIME_OVERLAP");
                    var interval=new WorkInterval{AssignmentId=assignment.Id,UserId=scope.User.Id,StartUtc=sessions.Now,HourlyCost=e.HourlyCost};db.Add(interval);result=interval.Id;Invalidate(task);break;
                case "Stop":
                    var open=intervals.SingleOrDefault(x=>x.Id==command.TargetId&&x.EndUtc==null&&x.UserId==scope.User.Id);Need(open is not null&&Editable());open!.EndUtc=sessions.Now;open.StopReason=command.Reason;break;
                case "Complete":
                    Need(Editable()&&task is not null&&Text(command.Evidence));
                    Need(assignments.Any(x=>x.TaskId==task!.Id&&x.UserId==scope.User.Id&&x.Active&&x.Primary&&x.AcceptedUtc!=null));
                    var ta=assignments.Where(x=>x.TaskId==task!.Id).Select(x=>x.Id).ToArray();Need(intervals.Any(x=>ta.Contains(x.AssignmentId))&&!intervals.Any(x=>ta.Contains(x.AssignmentId)&&x.EndUtc==null),"WO_TIME_OPEN");
                    var failedAt=await db.Set<QualityAttempt>().Where(x=>x.TaskId==task!.Id&&!x.Passed).MaxAsync(x=>(DateTime?)x.OccurredUtc);
                    Need(!failedAt.HasValue||intervals.Any(x=>ta.Contains(x.AssignmentId)&&x.StartUtc>=failedAt.Value),"WO_REWORK_TIME_REQUIRED");
                    task!.Result=command.Evidence;task.Complete=true;task.Revision++;e.State=tasks.All(x=>x.Complete)?"AwaitingQC":"InProgress";e.ReviewedCost=null;break;
                case "Rework":
                    Need(Editable()&&task is not null&&Text(command.Evidence));task!.Result=command.Evidence;Invalidate(task);break;
                case "QC":
                    Need(e.State is "AwaitingQC" or "QCFailed" or "QCPassed"&&task is {Complete:true}&&Text(command.Evidence));
                    var checklist=e.Checklist.Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);
                    Need(command.Checks is not null&&command.Checks.Length==checklist.Length&&command.Checks.Select(x=>x.Label).SequenceEqual(checklist)&&command.Checks.All(x=>Text(x.Evidence,1000))&&command.Flag==command.Checks.All(x=>x.Passed),"WO_CHECKLIST_INCOMPLETE");
                    Need(!assignments.Any(x=>x.TaskId==task!.Id&&x.UserId==scope.User.Id),"WO_QC_SEPARATION");
                    Need(!intervals.Any(x=>x.EndUtc==null),"WO_TIME_OPEN");
                    if(!command.Flag)Need(command.RelatedId.HasValue&&assignments.Any(x=>x.TaskId==task!.Id&&x.UserId==command.RelatedId));
                    var attempt=new QualityAttempt{TaskId=task!.Id,Revision=task.Revision,InspectorId=scope.User.Id,OccurredUtc=sessions.Now,Passed=command.Flag,SafetyDefect=!command.Flag,Checklist=e.Checklist,Evidence=command.Evidence,ResponsibleUserId=command.RelatedId};db.Add(attempt);result=attempt.Id;
                    for(var n=0;n<command.Checks!.Length;n++){var c=command.Checks[n];db.Add(new QualityCheckResult{AttemptId=attempt.Id,Position=n,Label=c.Label,Passed=c.Passed,Evidence=c.Evidence});}
                    if(!command.Flag){task.Complete=false;task.Revision++;e.State="QCFailed";}
                    else{await db.SaveChangesAsync();e.State=await AllQc(db,tasks)?"QCPassed":"AwaitingQC";}break;
                case "Hold":
                    Need(Editable()&&!intervals.Any(x=>x.EndUtc==null),"WO_TIME_OPEN");e.ResumeState=e.State;e.State="OnHold";break;
                case "Resume":Need(e.State=="OnHold");e.State=e.ResumeState;break;
                case "LinkPart":
                    Need(Editable()&&task is not null&&command.RelatedId.HasValue&&command.WarehouseId.HasValue);
                    var request=await db.Set<WorkOrderPartsRequest>().SingleOrDefaultAsync(x=>x.Id==command.RelatedId&&x.OrderId==id);
                    Need(request is not null&&!await db.Set<ExecutionPart>().AnyAsync(x=>x.RequestId==request.Id));
                    await WorkOrderTrialInventory.Stock(db,scope,command.WarehouseId!.Value,request!.ItemId,request.Quantity);
                    var part=new ExecutionPart{TaskId=task!.Id,RequestId=request.Id,WarehouseId=command.WarehouseId.Value,Approved=request.Quantity};db.Add(part);result=part.Id;break;
                case "Supply":case "Reserve":case "Release":case "Issue":case "Use":case "Return":case "AcceptReturn":case "Waste":case "CancelPart":
                    Need(Editable()||e.State=="Delivered"&&command.Action is "Return" or "AcceptReturn" or "CancelPart" or "Release");
                    var p=await db.Set<ExecutionPart>().SingleOrDefaultAsync(x=>x.Id==command.TargetId&&taskIds.Contains(x.TaskId));Need(p is not null);task=tasks.Single(x=>x.Id==p!.TaskId);
                    var req=await db.Set<WorkOrderPartsRequest>().SingleAsync(x=>x.Id==p!.RequestId);
                    if(command.Action=="CancelPart")
                    {
                        Need(p!.Reserved==0,"WO_STOCK_LIMIT");p.Cancelled=true;break;
                    }
                    Need(!p!.Cancelled||command.Action is "Return" or "AcceptReturn" or "Use" or "Waste");
                    if(command.Action is "Use" or "Return")Need(assignments.Any(x=>x.TaskId==task.Id&&x.UserId==scope.User.Id&&x.Active&&x.AcceptedUtc!=null));
                    result=await WorkOrderTrialInventory.Move(db,scope,sessions.Now,p.Id,p.WarehouseId,req.ItemId,command.Action,command.Quantity,command.Amount,command.RelatedId,command.Flag,p.Approved,p.Reserved);
                    if(command.Action=="Reserve")p.Reserved+=command.Quantity;
                    if(command.Action is "Issue" or "Release")p.Reserved-=command.Quantity;
                    if(command.Action is "Issue" or "Use" or "Waste")Invalidate(task);
                    e.ReviewedCost=null;break;
                case "Clearance":
                    Need(e.State=="QCPassed"&&Text(command.Evidence)&&command.Quantity is 0 or 1&&command.Amount>=0);
                    Need(command.Quantity==0?command.Amount==0:command.From.HasValue&&command.From.Value>sessions.Now);
                    e.ClearanceKind=command.Quantity==0?"SamplePaid":"SampleCredit";e.ClearanceReference=command.Evidence;e.Outstanding=command.Amount;e.DueUtc=command.From?.UtcDateTime;break;
                case "Deliver":
                    Need(e.State=="QCPassed"&&await AllQc(db,tasks)&&Text(e.ClearanceReference)&&Text(command.Evidence)&&Text(command.PolicyReference,160)&&command.Quantity>=(order.Odometer??0)&&decimal.Round(command.Quantity,1)==command.Quantity,"WO_HANDOVER_BLOCKED");
                    e.Recipient=command.PolicyReference;e.DeliveryEvidence=command.Evidence;e.DeliveryOdometer=command.Quantity;e.DeliveredUtc=sessions.Now;e.State="Delivered";break;
                case "ReviewCost":
                    Need(e.State=="Delivered"&&!intervals.Any(x=>x.EndUtc==null)&&await PartsClear(db,taskIds,id),"WO_RECONCILIATION");
                    e.ReviewedCost=await Cost(db,taskIds,intervals);break;
                case "Close":
                    Need(e.State=="Delivered"&&tasks.All(x=>x.Complete)&&!intervals.Any(x=>x.EndUtc==null)&&await AllQc(db,tasks)&&await PartsClear(db,taskIds,id)&&e.ReviewedCost.HasValue,"WO_RECONCILIATION");e.State="Closed";foreach(var a in assignments)a.Active=false;break;
                case "Cancel":
                    Need(e.State!="Delivered"&&!intervals.Any(x=>x.EndUtc==null)&&await PartsClear(db,taskIds,id),"WO_RECONCILIATION");e.State="Cancelled";foreach(var a in assignments)a.Active=false;break;
                case "Warranty":
                    Need(e.State=="Closed"&&task is not null&&Text(command.Evidence)&&command.PolicyReference is "Business" or "Supplier" or "Customer" or "Shared");
                    Need(e.DeliveredUtc.HasValue&&sessions.Now<=e.DeliveredUtc.Value.AddDays(e.WarrantyDays)&&command.Quantity>=e.DeliveryOdometer&&command.Quantity-e.DeliveryOdometer<=e.WarrantyDistance,"WO_WARRANTY_REVIEW");
                    var original=await db.Set<EstimateDraftLine>().SingleAsync(x=>x.Id==task!.EstimateLineId);
                    var next=(await db.Set<RepairOrder>().Where(x=>x.CompanyId==order.CompanyId).MaxAsync(x=>(long?)x.Number)??0)+1;
                    var follow=new RepairOrder{CompanyId=order.CompanyId,BranchId=order.BranchId,Number=next,Code=$"WO-{sessions.Now.AddHours(7):yyyy}-{next:D6}",CreateKey=command.RequestId,CreateHash=hash,VehicleId=order.VehicleId,CustomerId=order.CustomerId,CustomerName=order.CustomerName,VehicleIdentifier=order.VehicleIdentifier,VehicleDescription=order.VehicleDescription,Complaint=command.Reason,Condition="Warranty intake: inspection pending",Odometer=command.Quantity,OdometerUnit=order.OdometerUnit,CreatedBy=scope.User.Id,CreatedUtc=sessions.Now};db.Add(follow);
                    db.Add(new RepairRequestLine{OrderId=follow.Id,ServiceId=original.ServiceId,CatalogVersion=original.CatalogVersion,Code=original.Code,Name=original.Name,Unit=original.Unit});
                    db.Add(new RepairEvent{OrderId=follow.Id,Version=1,Action="WarrantyDraft",ActorId=scope.User.Id,ActorName=scope.User.DisplayName,OccurredUtc=sessions.Now});
                    db.Add(new WarrantyCase{SourceOrderId=id,SourceTaskId=task!.Id,NewOrderId=follow.Id,Terms=e.WarrantyTerms,Diagnosis=command.Evidence,CostBearer=command.PolicyReference,OpenedUtc=sessions.Now});result=follow.Id;break;
                default:throw new ApiError(400,"VALIDATION_FAILED");
            }
        }
        order.Version++;
        var history=new ExecutionEvent{OrderId=id,RequestId=command.RequestId,Hash=hash,Version=order.Version,Action=command.Action,BeforeState=before,AfterState=execution!.State,ActorId=scope.User.Id,OccurredUtc=sessions.Now,Reason=command.Reason,ResultId=result};db.Add(history);
        db.Add(new RepairEvent{OrderId=id,Version=order.Version,Action="Trial."+command.Action,ActorId=scope.User.Id,ActorName=scope.User.DisplayName,OccurredUtc=sessions.Now});
        sessions.Audit(scope.User,"WorkOrder.Trial."+command.Action,id.ToString(),scope.BranchId,JsonSerializer.Serialize(new{order.Version,history.BeforeState,history.AfterState,result}));
        await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(history);
    }
    private static async Task<bool> AllQc(AppDbContext db,List<ExecutionTask> tasks)
    {
        foreach(var t in tasks){var q=await db.Set<QualityAttempt>().Where(x=>x.TaskId==t.Id&&x.Revision==t.Revision).OrderByDescending(x=>x.OccurredUtc).ThenByDescending(x=>x.Id).FirstOrDefaultAsync();if(!t.Complete||q is not{Passed:true,SafetyDefect:false})return false;}return tasks.Count>0;
    }
    private static async Task<bool> PartsClear(AppDbContext db,Guid[] tasks,Guid order)
    {
        var parts=await db.Set<ExecutionPart>().Where(x=>tasks.Contains(x.TaskId)).ToArrayAsync();
        if(await db.Set<WorkOrderPartsRequest>().AnyAsync(x=>x.OrderId==order&&!parts.Select(p=>p.RequestId).Contains(x.Id)))return false;
        foreach(var p in parts){var b=await WorkOrderTrialInventory.Balance(db,p.Id);if(p.Reserved!=0||b.Held!=0||b.PendingReturn!=0||!p.Cancelled&&b.Issued!=p.Approved)return false;}return true;
    }
    private static async Task<decimal> Cost(AppDbContext db,Guid[] tasks,List<WorkInterval> intervals)
    {
        var partIds=await db.Set<ExecutionPart>().Where(x=>tasks.Contains(x.TaskId)).Select(x=>x.Id).ToArrayAsync();
        var moves=await db.Set<WorkOrderTrialMovement>().Where(x=>partIds.Contains(x.PartId)&&(x.Kind=="Use"||x.Kind=="Waste"||x.Kind=="ReturnQuarantine")).ToListAsync();
        return decimal.Round(intervals.Sum(x=>(decimal)((x.EndUtc!.Value-x.StartUtc).Ticks)/TimeSpan.TicksPerHour*x.HourlyCost)+moves.Sum(x=>x.TotalCost),8,MidpointRounding.ToEven);
    }
}


