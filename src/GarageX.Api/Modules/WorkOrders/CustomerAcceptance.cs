// File role: Customer estimate-selection evidence and confirmation.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders;

// Evidence of a customer's statement is not authorization to bypass unpublished commercial policies.
public sealed class CustomerAcceptanceEvidence
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EstimateId { get; set; }
    public Guid RequestId { get; set; }
    [JsonIgnore] public string RequestHash { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string AuthorityReference { get; set; } = "";
    public string Channel { get; set; } = "";
    public string EvidenceReference { get; set; } = "";
    public DateTime AcceptedUtc { get; set; }
    public Guid RecordedBy { get; set; }
    public string RecorderName { get; set; } = "";
    public DateTime RecordedUtc { get; set; }
    public string SelectedLineIds { get; set; } = "";
}
public sealed record AcceptanceEvidenceInput(Guid RequestId,int Version,Guid[] LineIds,string CustomerName,string AuthorityReference,string Channel,string EvidenceReference,string AcceptedAt);
public sealed record ConfirmEstimateInput(int Version);
public static class CustomerAcceptance
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var e=model.Entity<CustomerAcceptanceEvidence>();e.ToTable("WorkOrderCustomerAcceptanceEvidence");e.HasKey(x=>x.Id);
        e.HasOne<EstimateDraft>().WithMany().HasForeignKey(x=>x.EstimateId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x=>x.EstimateId).IsUnique();e.Property(x=>x.RequestHash).HasMaxLength(64);
        e.Property(x=>x.CustomerName).HasMaxLength(160);e.Property(x=>x.RecorderName).HasMaxLength(160);
        e.Property(x=>x.AuthorityReference).HasMaxLength(500);e.Property(x=>x.EvidenceReference).HasMaxLength(1000);
        e.Property(x=>x.Channel).HasMaxLength(24);e.Property(x=>x.SelectedLineIds).HasMaxLength(1200);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/workorders/{id:guid}/estimates/{estimateId:guid}").RequireAuthorization();
        routes.MapPost("/customer-evidence",async(Guid id,Guid estimateId,AcceptanceEvidenceInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);
            var scope=await scopes.Require(http,permission:"workorders.recordCustomerEvidence");
            var order=await db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId);
            if(order is null)return Results.NotFound();
            var estimate=await db.Set<EstimateDraft>().SingleOrDefaultAsync(x=>x.Id==estimateId&&x.OrderId==id);if(estimate is null)return Results.NotFound();
            bool Text(string? v,int max)=>!string.IsNullOrWhiteSpace(v)&&v.Length<=max;
            if(input.RequestId==Guid.Empty||input.LineIds is null||input.LineIds.Length is <1 or >30||input.LineIds.Distinct().Count()!=input.LineIds.Length||!Text(input.CustomerName,160)||!Text(input.AuthorityReference,500)||!Text(input.EvidenceReference,1000)||input.Channel is not("SignedDocument" or "Message" or "RecordedCall")||!ServiceCatalog.TryTime(input.AcceptedAt,out var at))return ApiError.Result(400,"VALIDATION_FAILED");
            var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(input))));
            var existing=await db.Set<CustomerAcceptanceEvidence>().SingleOrDefaultAsync(x=>x.EstimateId==estimateId);
            if(existing is not null)return existing.RequestId==input.RequestId&&existing.RequestHash==hash?Results.Ok(new{evidence=existing,orderVersion=order.Version,canStartWork=false}):ApiError.Result(409,"EST_EVIDENCE_EXISTS");
            if(await db.Set<Execution.WorkExecution>().AnyAsync(x=>x.OrderId==id)||order.Version!=input.Version||order.Status!="Received")return ApiError.Result(409,"WORKORDER_LOCKED");
            if(await db.Set<EstimateDraft>().AnyAsync(x=>x.OrderId==id&&x.Revision>estimate.Revision))return ApiError.Result(409,"EST_REVISION_STALE");
            if(at.UtcDateTime<estimate.CreatedUtc||at.UtcDateTime>sessions.Now)return ApiError.Result(400,"EST_EVIDENCE_TIME_INVALID");
            var lines=await db.Set<EstimateDraftLine>().Where(x=>x.EstimateId==estimateId&&input.LineIds.Contains(x.Id)).ToArrayAsync();
            if(lines.Length!=input.LineIds.Length||lines.Any(x=>x.ProposedUnitPrice is null))return ApiError.Result(400,"EST_EVIDENCE_LINES_INVALID");
            var evidence=new CustomerAcceptanceEvidence{EstimateId=estimateId,RequestId=input.RequestId,RequestHash=hash,CustomerName=input.CustomerName.Trim(),AuthorityReference=input.AuthorityReference.Trim(),Channel=input.Channel,EvidenceReference=input.EvidenceReference.Trim(),AcceptedUtc=at.UtcDateTime,RecordedBy=scope.User.Id,RecorderName=scope.User.DisplayName,RecordedUtc=sessions.Now,SelectedLineIds=JsonSerializer.Serialize(input.LineIds.Order())};
            db.Add(evidence);order.Version++;
            db.Add(new RepairEvent{OrderId=id,Version=order.Version,Action="CustomerEvidenceRecorded",ActorId=scope.User.Id,ActorName=scope.User.DisplayName,OccurredUtc=sessions.Now});
            sessions.Audit(scope.User,"WorkOrder.CustomerEvidenceRecorded",evidence.Id.ToString(),scope.BranchId,JsonSerializer.Serialize(new{orderId=id,estimateId,estimate.Revision,lineCount=lines.Length}));
            await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(new{evidence,orderVersion=order.Version,canStartWork=false});
        });
        routes.MapPost("/confirm",async(Guid id,Guid estimateId,ConfirmEstimateInput input,HttpContext http,AppDbContext db,ScopeService scopes)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,permission:"workorders.recordCustomerEvidence");
            var order=await db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId);
            if(order is null||!await db.Set<EstimateDraft>().AnyAsync(x=>x.Id==estimateId&&x.OrderId==id))return Results.NotFound();
            if(await db.Set<Execution.WorkExecution>().AnyAsync(x=>x.OrderId==id)||order.Version!=input.Version||order.Status!="Received")return ApiError.Result(409,"WORKORDER_LOCKED");
            var latest=await db.Set<EstimateDraft>().Where(x=>x.OrderId==id).OrderByDescending(x=>x.Revision).Select(x=>x.Id).FirstAsync();
            if(latest!=estimateId)return ApiError.Result(409,"EST_REVISION_STALE");
            if(!await db.Set<CustomerAcceptanceEvidence>().AnyAsync(x=>x.EstimateId==estimateId))return ApiError.Result(409,"EST_EVIDENCE_REQUIRED");
            // No published price/tax/discount resolver exists yet. Evidence never substitutes for it.
            return ApiError.Result(409,"EST_COMMERCIAL_POLICY_PENDING");
        });
    }
}

