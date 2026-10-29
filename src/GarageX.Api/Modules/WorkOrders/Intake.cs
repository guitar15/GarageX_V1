// File role: Repair-order intake, service snapshots, events and receive transition.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Crm;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders;

public sealed class RepairOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public long Number { get; set; }
    public string Code { get; set; } = "";
    public Guid CreateKey { get; set; }
    [System.Text.Json.Serialization.JsonIgnore] public string CreateHash { get; set; } = "";
    public Guid? ReceiveKey { get; set; }
    public Guid VehicleId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string VehicleIdentifier { get; set; } = "";
    public string VehicleDescription { get; set; } = "";
    public string Status { get; set; } = "Draft";
    public string Complaint { get; set; } = "";
    public string Condition { get; set; } = "";
    public decimal? Odometer { get; set; }
    public string OdometerUnit { get; set; } = "km";
    public string MileageReason { get; set; } = "";
    public Guid CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public Guid? ReceivedBy { get; set; }
    public string ReceiverName { get; set; } = "";
    public DateTime? ReceivedUtc { get; set; }
    public int Version { get; set; } = 1;
}
public sealed class RepairRequestLine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid ServiceId { get; set; }
    public int CatalogVersion { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal? StandardHours { get; set; }
}
public sealed class RepairEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public int Version { get; set; }
    public string Action { get; set; } = "";
    public Guid ActorId { get; set; }
    public string ActorName { get; set; } = "";
    public DateTime OccurredUtc { get; set; }
}
public sealed record RepairInput(Guid RequestId, Guid VehicleId, Guid CustomerId, string? Complaint, string? Condition, decimal? Odometer, string OdometerUnit, string? MileageReason, Guid[] ServiceIds, int Version);
public sealed record ReceiveInput(Guid RequestId, int Version);

public static class Intake
{
    /// <summary>Check whether the branch already has repair orders.</summary>
    public static Task<bool> HasBranchWork(AppDbContext db, Guid company, Guid branch) => db.Set<RepairOrder>().AnyAsync(x=>x.CompanyId==company&&x.BranchId==branch);
    /// <summary>Check whether the customer is referenced by repair orders.</summary>
    public static Task<bool> HasCustomerWork(AppDbContext db, Guid company, Guid customer) => db.Set<RepairOrder>().AnyAsync(x=>x.CompanyId==company&&x.CustomerId==customer);
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        Estimates.Configure(model);
        PartsRequests.Configure(model);
        Execution.ExecutionMapping.Configure(model);
        var j=model.Entity<RepairOrder>();j.ToTable("WorkOrders");j.HasKey(x=>x.Id);
        j.HasIndex(x=>new{x.CompanyId,x.Number}).IsUnique();j.HasIndex(x=>new{x.CompanyId,x.BranchId,x.CreateKey}).IsUnique();
        j.HasIndex(x=>new{x.CompanyId,x.BranchId,x.CreatedUtc});j.HasIndex(x=>new{x.CompanyId,x.VehicleId,x.ReceivedUtc});
        j.HasOne<Vehicle>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.VehicleId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        j.HasOne<Customer>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.CustomerId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        j.HasOne<BranchRecord>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BranchId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        j.Property(x=>x.Version).IsConcurrencyToken();j.Property(x=>x.Code).HasMaxLength(40);j.Property(x=>x.CreateHash).HasMaxLength(64);
        j.Property(x=>x.Status).HasMaxLength(20);j.Property(x=>x.CustomerName).HasMaxLength(160);j.Property(x=>x.VehicleIdentifier).HasMaxLength(120);j.Property(x=>x.VehicleDescription).HasMaxLength(330);
        j.Property(x=>x.Complaint).HasMaxLength(2000);j.Property(x=>x.Condition).HasMaxLength(2000);j.Property(x=>x.MileageReason).HasMaxLength(500);j.Property(x=>x.OdometerUnit).HasMaxLength(4);j.Property(x=>x.Odometer).HasPrecision(12,1);j.Property(x=>x.ReceiverName).HasMaxLength(160);
        var l=model.Entity<RepairRequestLine>();l.ToTable("WorkOrderRequestLines");l.HasKey(x=>x.Id);l.HasIndex(x=>new{x.OrderId,x.ServiceId}).IsUnique();l.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);l.HasOne<ServiceDefinition>().WithMany().HasForeignKey(x=>x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        l.Property(x=>x.Code).HasMaxLength(32);l.Property(x=>x.Name).HasMaxLength(160);l.Property(x=>x.Unit).HasMaxLength(16);l.Property(x=>x.StandardHours).HasPrecision(8,4);
        var h=model.Entity<RepairEvent>();h.ToTable("WorkOrderEvents");h.HasKey(x=>x.Id);h.HasIndex(x=>new{x.OrderId,x.Version}).IsUnique();h.HasOne<RepairOrder>().WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);h.Property(x=>x.Action).HasMaxLength(32);h.Property(x=>x.ActorName).HasMaxLength(160);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        Estimates.Map(app);
        PartsRequests.Map(app);
        Execution.ExecutionEndpoints.Map(app);
        var routes=app.MapGroup("/api/workorders").RequireAuthorization();
        routes.MapGet("",async(HttpContext http,AppDbContext db,ScopeService scopes,int? page,int? pageSize,string? search)=>{
            var s=await scopes.Require(http,permission:"workorders.read");var n=page??1;var size=pageSize??20;var term=search?.Trim()??"";
            if(n is <1 or >100000||size is <1 or >100||term.Length>80)return ApiError.Result(400,"VALIDATION_FAILED");
            var q=db.Set<RepairOrder>().AsNoTracking().Where(x=>x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId);
            if(term!="")q=q.Where(x=>x.Code.Contains(term)||x.CustomerName.Contains(term)||x.VehicleIdentifier.Contains(term));
            return Results.Ok(new{items=await q.OrderByDescending(x=>x.Number).Skip((n-1)*size).Take(size).ToListAsync(),total=await q.CountAsync()});
        });
        routes.MapGet("/{id:guid}",async(Guid id,HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var s=await scopes.Require(http,permission:"workorders.read");var j=await Find(db,s,id);return j is null?Results.NotFound():await Detail(db,j);
        });
        routes.MapPost("",(RepairInput i,HttpContext h,AppDbContext d,ScopeService s,SessionService a)=>Save(null,i,h,d,s,a));
        routes.MapPut("/{id:guid}",(Guid id,RepairInput i,HttpContext h,AppDbContext d,ScopeService s,SessionService a)=>Save(id,i,h,d,s,a));
        routes.MapPost("/{id:guid}/receive",Receive);
    }
    /// <summary>Look up the requested record within the current authorized scope.</summary>
    private static Task<RepairOrder?> Find(AppDbContext db,AccessScope s,Guid id)=>db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId);
    /// <summary>Build the detailed response with related records and history.</summary>
    private static async Task<IResult> Detail(AppDbContext db,RepairOrder j)=>Results.Ok(new{order=j,readiness=await WorkReadiness.Read(db,j),lines=await db.Set<RepairRequestLine>().Where(x=>x.OrderId==j.Id).OrderBy(x=>x.Code).ToListAsync(),history=await db.Set<RepairEvent>().Where(x=>x.OrderId==j.Id).OrderBy(x=>x.Version).ToListAsync()});
    /// <summary>Append an order event and audit record for a state change.</summary>
    private static void Event(AppDbContext db,RepairOrder j,AccessScope s,SessionService sessions,string action)
    {
        db.Add(new RepairEvent{OrderId=j.Id,Version=j.Version,Action=action,ActorId=s.User.Id,ActorName=s.User.DisplayName,OccurredUtc=sessions.Now});
        sessions.Audit(s.User,"WorkOrder."+action,j.Id.ToString(),s.BranchId,JsonSerializer.Serialize(new{j.Version,j.Status}));
    }
    /// <summary>Replace requested service lines with stable catalog snapshots.</summary>
    private static async Task SetSnapshots(AppDbContext db,RepairOrder j,IEnumerable<Guid> ids)
    {
        j.CustomerName=await Vehicles.CustomerName(db,j.CompanyId,j.CustomerId);var vehicle=await Vehicles.Snapshot(db,j.CompanyId,j.VehicleId);j.VehicleIdentifier=vehicle.Identifier;j.VehicleDescription=vehicle.Description;
        var snapshots=await ServiceCatalog.RequestSnapshots(db,j.CompanyId,ids.ToArray());
        var old=await db.Set<RepairRequestLine>().Where(x=>x.OrderId==j.Id).ToListAsync();db.RemoveRange(old);
        // Flush removal before replacing unique service lines, within the enclosing transaction.
        if(old.Count>0)await db.SaveChangesAsync();
        foreach(var p in snapshots)db.Add(new RepairRequestLine{OrderId=j.Id,ServiceId=p.Id,CatalogVersion=p.Version,Code=p.Code,Name=p.Name,Unit=p.UnitCode,StandardHours=p.StandardHours});
    }
    /// <summary>Validate and save an authorized scoped record, including concurrency and audit checks.</summary>
    private static async Task<IResult> Save(Guid? id,RepairInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)
    {
        await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var s=await scopes.Require(http,permission:"workorders.write");
        if(input.RequestId==Guid.Empty||input.VehicleId==Guid.Empty||input.CustomerId==Guid.Empty||input.ServiceIds is null||input.ServiceIds.Length>30||input.ServiceIds.Distinct().Count()!=input.ServiceIds.Length||(input.Complaint?.Length??0)>2000||(input.Condition?.Length??0)>2000||(input.MileageReason?.Length??0)>500||input.OdometerUnit is not("km" or "mile")||(input.Odometer is {} miles&&(miles<0||miles>999999999||decimal.Round(miles,1)!=miles)))return ApiError.Result(400,"VALIDATION_FAILED");
        var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(input))));
        if(id is null){var replay=await db.Set<RepairOrder>().SingleOrDefaultAsync(x=>x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId&&x.CreateKey==input.RequestId);if(replay is not null)return replay.CreateHash==hash?await Detail(db,replay):ApiError.Result(409,"REQUEST_CONFLICT");}
        var j=id.HasValue?await Find(db,s,id.Value):new RepairOrder{CompanyId=s.User.CompanyId,BranchId=s.BranchId,VehicleId=input.VehicleId,CustomerId=input.CustomerId,CreateKey=input.RequestId,CreateHash=hash,CreatedBy=s.User.Id,CreatedUtc=sessions.Now};
        if(j is null)return Results.NotFound();
        if(id.HasValue&&(j.Version!=input.Version||j.Status!="Draft"))return ApiError.Result(409,"WORKORDER_LOCKED");
        if(id.HasValue&&(j.VehicleId!=input.VehicleId||j.CustomerId!=input.CustomerId))return ApiError.Result(400,"WORKORDER_PARTIES_LOCKED");
        if(!id.HasValue){j.Number=(await db.Set<RepairOrder>().Where(x=>x.CompanyId==s.User.CompanyId).MaxAsync(x=>(long?)x.Number)??0)+1;j.Code=$"WO-{sessions.Now.AddHours(7):yyyy}-{j.Number:D6}";db.Add(j);}else j.Version++;
        j.Complaint=input.Complaint?.Trim()??"";j.Condition=input.Condition?.Trim()??"";j.Odometer=input.Odometer;j.OdometerUnit=input.OdometerUnit;j.MileageReason=input.MileageReason?.Trim()??"";
        await SetSnapshots(db,j,input.ServiceIds);Event(db,j,s,sessions,id.HasValue?"DraftUpdated":"DraftCreated");await db.SaveChangesAsync();await tx.CommitAsync();return await Detail(db,j);
    }
    /// <summary>Move an intake order into the received state after version and scope checks.</summary>
    private static async Task<IResult> Receive(Guid id,ReceiveInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)
    {
        await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var s=await scopes.Require(http,permission:"workorders.receive");var j=await Find(db,s,id);if(j is null)return Results.NotFound();
        if(input.RequestId==Guid.Empty)return ApiError.Result(400,"VALIDATION_FAILED");
        if(j.Status=="Received"&&j.ReceiveKey==input.RequestId&&j.Version==input.Version+1)return await Detail(db,j);
        if(j.Status!="Draft"||j.Version!=input.Version)return ApiError.Result(409,"WORKORDER_LOCKED");
        if(j.Odometer is null||string.IsNullOrWhiteSpace(j.Complaint)||string.IsNullOrWhiteSpace(j.Condition))return ApiError.Result(400,"INTAKE_INCOMPLETE");
        var previous=await db.Set<RepairOrder>().Where(x=>x.CompanyId==j.CompanyId&&x.VehicleId==j.VehicleId&&x.Status=="Received").OrderByDescending(x=>x.ReceivedUtc).ThenByDescending(x=>x.Number).FirstOrDefaultAsync();
        decimal Km(RepairOrder order)=>order.Odometer!.Value*(order.OdometerUnit=="mile"?1.609344m:1m);
        if(previous is not null&&Km(j)<Km(previous)&&string.IsNullOrWhiteSpace(j.MileageReason))return ApiError.Result(400,"MILEAGE_REASON_REQUIRED");
        var ids=await db.Set<RepairRequestLine>().Where(x=>x.OrderId==id).Select(x=>x.ServiceId).ToArrayAsync();await SetSnapshots(db,j,ids);
        j.Status="Received";j.ReceiveKey=input.RequestId;j.ReceivedBy=s.User.Id;j.ReceiverName=s.User.DisplayName;j.ReceivedUtc=sessions.Now;j.Version++;
        Event(db,j,s,sessions,"Received");await db.SaveChangesAsync();await tx.CommitAsync();return await Detail(db,j);
    }
}


