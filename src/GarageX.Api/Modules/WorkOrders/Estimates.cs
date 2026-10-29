// File role: Versioned estimate drafts linked to a scoped repair order.
using System.Globalization;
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

public sealed class EstimateDraft
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public int Revision { get; set; }
    public Guid RequestId { get; set; }
    [JsonIgnore] public string RequestHash { get; set; } = "";
    public string Currency { get; set; } = "";
    public string Reason { get; set; } = "";
    public Guid CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
}
public sealed class EstimateDraftLine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EstimateId { get; set; }
    public Guid ServiceId { get; set; }
    public int CatalogVersion { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal Quantity { get; set; }
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal? ProposedUnitPrice { get; set; }
}
public sealed record EstimateLineInput(Guid ServiceId,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Quantity,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? ProposedUnitPrice);
public sealed record EstimateInput(Guid RequestId, int Version, string Currency, string Reason, EstimateLineInput[] Lines);

public static class Estimates
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        CustomerAcceptance.Configure(model);
        var e=model.Entity<EstimateDraft>();e.ToTable("WorkOrderEstimateDrafts");e.HasKey(x=>x.Id);
        e.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x=>new{x.OrderId,x.Revision}).IsUnique();e.HasIndex(x=>new{x.OrderId,x.RequestId}).IsUnique();
        e.Property(x=>x.Currency).HasMaxLength(3);e.Property(x=>x.Reason).HasMaxLength(1000);e.Property(x=>x.RequestHash).HasMaxLength(64);
        var l=model.Entity<EstimateDraftLine>();l.ToTable("WorkOrderEstimateDraftLines");l.HasKey(x=>x.Id);
        l.HasOne<EstimateDraft>().WithMany().HasForeignKey(x=>x.EstimateId).OnDelete(DeleteBehavior.Restrict);
        l.HasOne<ServiceDefinition>().WithMany().HasForeignKey(x=>x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        l.HasIndex(x=>new{x.EstimateId,x.ServiceId}).IsUnique();l.Property(x=>x.Code).HasMaxLength(32);l.Property(x=>x.Name).HasMaxLength(160);l.Property(x=>x.Unit).HasMaxLength(16);
        l.Property(x=>x.Quantity).HasPrecision(11,4);l.Property(x=>x.ProposedUnitPrice).HasPrecision(18,4);
    }
    /// <summary>Look up the requested record within the current authorized scope.</summary>
    private static Task<RepairOrder?> Find(AppDbContext db, AccessScope scope, Guid id)=>db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId);
    /// <summary>Build the response for the current draft and related details.</summary>
    private static async Task<object> Result(AppDbContext db, EstimateDraft draft)
    {
        var lines=await db.Set<EstimateDraftLine>().AsNoTracking().Where(x=>x.EstimateId==draft.Id).OrderBy(x=>x.Code).ToArrayAsync();
        var evidence=await db.Set<CustomerAcceptanceEvidence>().AsNoTracking().SingleOrDefaultAsync(x=>x.EstimateId==draft.Id);
        return new {draft,lines,evidence,canStartWork=false,unroundedProposedSubtotal=lines.All(x=>x.ProposedUnitPrice.HasValue)?lines.Sum(x=>x.Quantity*x.ProposedUnitPrice!.Value).ToString("0.############################",CultureInfo.InvariantCulture):null,
            canRequestCustomerApproval=false,blockers=new[]{"EST_PRICE_POLICY_PENDING","EST_TAX_DISCOUNT_PENDING","EST_CUSTOMER_APPROVAL_PENDING"}};
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        CustomerAcceptance.Map(app);
        var routes=app.MapGroup("/api/workorders/{id:guid}/estimates").RequireAuthorization();
        routes.MapGet("",async(Guid id,HttpContext http,AppDbContext db,ScopeService scopes,int? page)=>{
            var scope=await scopes.Require(http,permission:"workorders.read");if(await Find(db,scope,id) is null)return Results.NotFound();
            var n=page??1;if(n<1||n>100000)return ApiError.Result(400,"VALIDATION_FAILED");
            var q=db.Set<EstimateDraft>().AsNoTracking().Where(x=>x.OrderId==id);
            var drafts=await q.OrderByDescending(x=>x.Revision).Skip((n-1)*20).Take(20).ToListAsync();var items=new List<object>();foreach(var draft in drafts)items.Add(await Result(db,draft));
            return Results.Ok(new{items,total=await q.CountAsync()});
        });
        routes.MapPost("",async(Guid id,EstimateInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,permission:"workorders.write");
            var order=await Find(db,scope,id);if(order is null)return Results.NotFound();
            if(input.RequestId==Guid.Empty||input.Lines is null||input.Lines.Length is <1 or >30||input.Lines.Any(x=>x is null)||input.Lines.Select(x=>x.ServiceId).Distinct().Count()!=input.Lines.Length||!DraftEndpoints.ValidCurrency(input.Currency)||string.IsNullOrWhiteSpace(input.Reason)||input.Reason.Length>1000||input.Lines.Any(x=>x.Quantity<=0||x.Quantity>1000000||decimal.Round(x.Quantity,4)!=x.Quantity||x.ProposedUnitPrice is {} price&&(price<=0||price>=100000000000000m||decimal.Round(price,4)!=price)))return ApiError.Result(400,"VALIDATION_FAILED");
            var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(input))));
            var existing=await db.Set<EstimateDraft>().SingleOrDefaultAsync(x=>x.OrderId==id&&x.RequestId==input.RequestId);
            if(existing is not null)return existing.RequestHash==hash?Results.Ok(new{estimate=await Result(db,existing),orderVersion=order.Version}):ApiError.Result(409,"REQUEST_CONFLICT");
            if(await db.Set<Execution.WorkExecution>().AnyAsync(x=>x.OrderId==id)||order.Status!="Received"||order.Version!=input.Version)return ApiError.Result(409,"WORKORDER_LOCKED");
            var snapshots=await ServiceCatalog.RequestSnapshots(db,scope.User.CompanyId,input.Lines.Select(x=>x.ServiceId).ToArray());
            var draft=new EstimateDraft{OrderId=id,Revision=(await db.Set<EstimateDraft>().Where(x=>x.OrderId==id).MaxAsync(x=>(int?)x.Revision)??0)+1,RequestId=input.RequestId,RequestHash=hash,Currency=input.Currency,Reason=input.Reason.Trim(),CreatedBy=scope.User.Id,CreatedUtc=sessions.Now};db.Add(draft);
            foreach(var line in input.Lines){var s=snapshots.Single(x=>x.Id==line.ServiceId);db.Add(new EstimateDraftLine{EstimateId=draft.Id,ServiceId=s.Id,CatalogVersion=s.Version,Code=s.Code,Name=s.Name,Unit=s.UnitCode,Quantity=line.Quantity,ProposedUnitPrice=line.ProposedUnitPrice});}
            order.Version++;
            db.Add(new RepairEvent{OrderId=id,Version=order.Version,Action="EstimateDraftCreated",ActorId=scope.User.Id,ActorName=scope.User.DisplayName,OccurredUtc=sessions.Now});
            sessions.Audit(scope.User,"WorkOrder.EstimateDraftCreated",draft.Id.ToString(),scope.BranchId,JsonSerializer.Serialize(new{orderId=id,draft.Revision,draft.Reason}));
            await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(new{estimate=await Result(db,draft),orderVersion=order.Version});
        });
    }
}


