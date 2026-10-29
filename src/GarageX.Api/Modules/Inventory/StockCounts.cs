// File role: Stock-count observations; does not adjust live stock balances.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Inventory;

// Physical observations are not stock adjustments, opening balances or valuation entries.
public sealed class StockCountObservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid RequestId { get; set; }
    [JsonIgnore] public string RequestHash { get; set; } = "";
    public Guid WarehouseId { get; set; }
    public Guid BinId { get; set; }
    public Guid ItemId { get; set; }
    public int ItemVersion { get; set; }
    public string ItemCode { get; set; } = "";
    public string ItemName { get; set; } = "";
    public Guid BaseUnitId { get; set; }
    public string UnitName { get; set; } = "";
    public string WarehouseName { get; set; } = "";
    public string BinName { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal Quantity { get; set; }
    public string Reference { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTime CountedUtc { get; set; }
    public DateTime RecordedUtc { get; set; }
    public Guid RecordedBy { get; set; }
    public string RecorderName { get; set; } = "";
}
public sealed record StockCountInput(Guid RequestId, Guid WarehouseId, Guid BinId, Guid ItemId,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Quantity,
    string Reference, string Note, string CountedAt);

public static class StockCounts
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var e=model.Entity<StockCountObservation>();e.ToTable("InventoryStockCountObservations");e.HasKey(x=>x.Id);
        e.HasIndex(x=>new{x.CompanyId,x.BranchId,x.RequestId}).IsUnique();
        e.HasIndex(x=>new{x.CompanyId,x.BranchId,x.RecordedUtc});
        e.HasOne<Warehouse>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BranchId,x.WarehouseId}).HasPrincipalKey(x=>new{x.CompanyId,x.BranchId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<StorageBin>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BranchId,x.BinId}).HasPrincipalKey(x=>new{x.CompanyId,x.BranchId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Item>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.ItemId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BaseUnitId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        e.Property(x=>x.RequestHash).HasMaxLength(64);e.Property(x=>x.ItemCode).HasMaxLength(32);
        foreach(var name in new[]{nameof(StockCountObservation.ItemName),nameof(StockCountObservation.UnitName),nameof(StockCountObservation.WarehouseName),nameof(StockCountObservation.BinName),nameof(StockCountObservation.RecorderName)})e.Property<string>(name).HasMaxLength(160);
        e.Property(x=>x.Reference).HasMaxLength(160);e.Property(x=>x.Note).HasMaxLength(1000);e.Property(x=>x.Quantity).HasPrecision(18,4);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/inventory/count-observations").RequireAuthorization();
        routes.MapGet("",async(HttpContext http,AppDbContext db,ScopeService scopes,int? page)=>{
            var s=await scopes.Require(http,permission:"stockCounts.read");var n=page??1;
            if(n is <1 or >100000)return ApiError.Result(400,"VALIDATION_FAILED");
            var q=db.Set<StockCountObservation>().AsNoTracking().Where(x=>x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId);
            return Results.Ok(new{items=await q.OrderByDescending(x=>x.RecordedUtc).ThenBy(x=>x.Id).Skip((n-1)*20).Take(20).ToArrayAsync(),total=await q.CountAsync(),stockAdjusted=false});
        });
        routes.MapPost("",async(StockCountInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);
            var s=await scopes.Require(http,permission:"stockCounts.write");
            if(input.RequestId==Guid.Empty||input.Quantity<0||input.Quantity>=100000000000000m||decimal.Round(input.Quantity,4)!=input.Quantity||string.IsNullOrWhiteSpace(input.Reference)||input.Reference.Length>160||input.Note is null||input.Note.Length>1000||!ServiceCatalog.TryTime(input.CountedAt,out var at)||at.UtcDateTime.Year<1000||at.UtcDateTime>sessions.Now)
                return ApiError.Result(400,"VALIDATION_FAILED");
            var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(input))));
            var replay=await db.Set<StockCountObservation>().SingleOrDefaultAsync(x=>x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId&&x.RequestId==input.RequestId);
            if(replay is not null)return replay.RequestHash==hash?Results.Ok(new{observation=replay,stockAdjusted=false}):ApiError.Result(409,"REQUEST_CONFLICT");
            var warehouse=await db.Set<Warehouse>().SingleOrDefaultAsync(x=>x.Id==input.WarehouseId&&x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId&&!x.Archived);
            var bin=await db.Set<StorageBin>().SingleOrDefaultAsync(x=>x.Id==input.BinId&&x.WarehouseId==input.WarehouseId&&x.CompanyId==s.User.CompanyId&&x.BranchId==s.BranchId&&!x.Archived);
            var item=await db.Set<Item>().SingleOrDefaultAsync(x=>x.Id==input.ItemId&&x.CompanyId==s.User.CompanyId&&!x.Archived);
            if(warehouse is null||bin is null||item is null)return ApiError.Result(400,"COUNT_REFERENCE_INVALID");
            var unit=await db.Set<UnitOfMeasure>().SingleOrDefaultAsync(x=>x.Id==item.BaseUnitId&&x.CompanyId==s.User.CompanyId&&!x.Archived);
            if(unit is null)return ApiError.Result(400,"COUNT_REFERENCE_INVALID");
            if(item.TrackingMode!="None")return ApiError.Result(400,"COUNT_TRACKING_REQUIRED");
            if(decimal.Round(input.Quantity,item.QuantityScale)!=input.Quantity)return ApiError.Result(400,"COUNT_QUANTITY_SCALE");
            var observation=new StockCountObservation{CompanyId=s.User.CompanyId,BranchId=s.BranchId,RequestId=input.RequestId,RequestHash=hash,WarehouseId=warehouse.Id,BinId=bin.Id,ItemId=item.Id,ItemVersion=item.Version,ItemCode=item.Code,ItemName=item.Name,BaseUnitId=unit.Id,UnitName=unit.Name,WarehouseName=warehouse.Name,BinName=bin.Name,Quantity=input.Quantity,Reference=input.Reference.Trim(),Note=input.Note.Trim(),CountedUtc=at.UtcDateTime,RecordedUtc=sessions.Now,RecordedBy=s.User.Id,RecorderName=s.User.DisplayName};
            db.Add(observation);sessions.Audit(s.User,"Inventory.CountObserved",observation.Id.ToString(),s.BranchId,JsonSerializer.Serialize(new{observation.ItemId,observation.WarehouseId,observation.BinId}));
            await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(new{observation,stockAdjusted=false});
        });
    }
}
