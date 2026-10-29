using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Inventory;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders.Execution;
public static class ExecutionEndpoints
{
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/workorders/{id:guid}/execution").RequireAuthorization();
        routes.MapGet("",async(Guid id,HttpContext http,AppDbContext db,ScopeService scopes)=>
        {
            var scope=await scopes.Require(http,permission:"workorders.read");
            var order=await db.Set<RepairOrder>().AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId);
            if(order is null)return Results.NotFound();
            if(!app.Environment.IsDevelopment())return Results.Ok(new{available=false});
            var grants=await Permissions.Effective(db,scope.User,scope.BranchId,scope.Role);
            var showCost=grants.Contains("workorders.close")||grants.Contains("workorders.trialStock");
            var execution=await db.Set<WorkExecution>().AsNoTracking().SingleOrDefaultAsync(x=>x.OrderId==id);
            var tasks=await db.Set<ExecutionTask>().AsNoTracking().Where(x=>x.OrderId==id).ToArrayAsync();var ids=tasks.Select(x=>x.Id).ToArray();
            var assignments=await db.Set<TechnicianAssignment>().AsNoTracking().Where(x=>ids.Contains(x.TaskId)).ToArrayAsync();var aids=assignments.Select(x=>x.Id).ToArray();
            var intervals=await db.Set<WorkInterval>().AsNoTracking().Where(x=>aids.Contains(x.AssignmentId)).Select(x=>new{x.Id,x.AssignmentId,x.UserId,x.StartUtc,x.EndUtc,x.StopReason}).ToArrayAsync();
            var parts=await db.Set<ExecutionPart>().AsNoTracking().Where(x=>ids.Contains(x.TaskId)).ToArrayAsync();var pids=parts.Select(x=>x.Id).ToArray();
            var movements=await db.Set<WorkOrderTrialMovement>().AsNoTracking().Where(x=>pids.Contains(x.PartId)).Select(x=>new{x.Id,x.PartId,x.SourceId,x.Kind,x.Quantity,UnitCost=showCost?(decimal?)x.UnitCost:null,x.OccurredUtc}).ToArrayAsync();
            var balances=new List<object>();foreach(var p in parts)balances.Add(new{p.Id,balance=await WorkOrderTrialInventory.Balance(db,p.Id)});
            var qc=await db.Set<QualityAttempt>().AsNoTracking().Where(x=>ids.Contains(x.TaskId)).OrderByDescending(x=>x.OccurredUtc).Take(100).ToArrayAsync();
            var qids=qc.Select(x=>x.Id).ToArray();
            var qualityChecks=await db.Set<QualityCheckResult>().AsNoTracking().Where(x=>qids.Contains(x.AttemptId)).OrderBy(x=>x.Position).ToArrayAsync();
            var history=await db.Set<ExecutionEvent>().AsNoTracking().Where(x=>x.OrderId==id).OrderByDescending(x=>x.Version).Take(100).ToArrayAsync();
            var warranty=await db.Set<WarrantyCase>().AsNoTracking().Where(x=>x.SourceOrderId==id||x.NewOrderId==id).ToArrayAsync();
            var technicians=await Modules.Hr.WorkOrderWorkforce.List(db,scope);
            var requests=await db.Set<WorkOrderPartsRequest>().AsNoTracking().Where(x=>x.OrderId==id).Select(x=>new{x.Id,x.ItemCode,x.Quantity}).ToArrayAsync();
            return Results.Ok(new{available=true,sampleOnly=true,version=order.Version,actorId=scope.User.Id,
                execution=execution is null?null:new{execution.State,execution.PolicyReference,execution.Checklist,execution.WarrantyDays,execution.WarrantyDistance,execution.WarrantyTerms,execution.ClearanceKind,execution.Outstanding,execution.DueUtc,execution.DeliveredUtc,execution.DeliveryOdometer,execution.Recipient,execution.DeliveryEvidence,ReviewedCost=showCost?execution.ReviewedCost:null},
                tasks,assignments,intervals,parts,movements,balances,qc,qualityChecks,history,warranty,technicians,requests});
        });
        if(app.Environment.IsDevelopment())routes.MapPost("/commands",ExecutionService.Execute);
    }
}
