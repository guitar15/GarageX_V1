using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Inventory;

// Isolated test ledger: it must never be included in operational inventory or accounting balances.
public sealed class WorkOrderTrialStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid ItemId { get; set; }
    public decimal OnHand { get; set; }
    public decimal Reserved { get; set; }
    public decimal Value { get; set; }
}
public sealed class WorkOrderTrialMovement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StockId { get; set; }
    public Guid PartId { get; set; }
    public Guid? SourceId { get; set; }
    public string Kind { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public Guid ActorId { get; set; }
    public DateTime OccurredUtc { get; set; }
}
public sealed record TrialPartBalance(decimal Issued, decimal Used, decimal Returned, decimal Waste, decimal PendingReturn)
{
    public decimal Held => Issued - Used - Returned - Waste;
}
public static class WorkOrderTrialInventory
{
    public static void Configure(ModelBuilder model)
    {
        var s=model.Entity<WorkOrderTrialStock>();s.ToTable("InventoryWorkOrderTrialStock");s.HasKey(x=>x.Id);
        s.HasIndex(x=>new{x.CompanyId,x.WarehouseId,x.ItemId}).IsUnique();
        s.HasOne<Warehouse>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BranchId,x.WarehouseId}).HasPrincipalKey(x=>new{x.CompanyId,x.BranchId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        s.HasOne<Item>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.ItemId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        s.Property(x=>x.OnHand).HasPrecision(18,4);s.Property(x=>x.Reserved).HasPrecision(18,4);s.Property(x=>x.Value).HasPrecision(24,8);
        var m=model.Entity<WorkOrderTrialMovement>();m.ToTable("InventoryWorkOrderTrialMovements");m.HasKey(x=>x.Id);
        m.HasOne<WorkOrderTrialStock>().WithMany().HasForeignKey(x=>x.StockId).OnDelete(DeleteBehavior.Restrict);
        m.HasOne<WorkOrderTrialMovement>().WithMany().HasForeignKey(x=>x.SourceId).OnDelete(DeleteBehavior.Restrict);
        m.HasIndex(x=>new{x.PartId,x.Kind});m.Property(x=>x.Kind).HasMaxLength(24);
        m.Property(x=>x.Quantity).HasPrecision(18,4);m.Property(x=>x.UnitCost).HasPrecision(18,8);m.Property(x=>x.TotalCost).HasPrecision(24,8);
    }
    public static async Task<WorkOrderTrialStock> Stock(AppDbContext db,AccessScope scope,Guid warehouse,Guid item,decimal quantity)
    {
        if(quantity<=0||quantity>1000000||!await db.Set<Warehouse>().AnyAsync(x=>x.Id==warehouse&&x.CompanyId==scope.User.CompanyId&&x.BranchId==scope.BranchId&&!x.Archived))throw new ApiError(400,"WO_STOCK_INVALID");
        var part=await db.Set<Item>().SingleOrDefaultAsync(x=>x.Id==item&&x.CompanyId==scope.User.CompanyId&&!x.Archived);
        if(part is null||part.TrackingMode!="None"||decimal.Round(quantity,part.QuantityScale)!=quantity)throw new ApiError(400,"PARTS_REQUEST_ITEM_INVALID");
        var stock=await db.Set<WorkOrderTrialStock>().SingleOrDefaultAsync(x=>x.CompanyId==scope.User.CompanyId&&x.WarehouseId==warehouse&&x.ItemId==item);
        if(stock is null){stock=new(){CompanyId=scope.User.CompanyId,BranchId=scope.BranchId,WarehouseId=warehouse,ItemId=item};db.Add(stock);}
        return stock;
    }
    public static async Task<TrialPartBalance> Balance(AppDbContext db,Guid partId)
    {
        var m=await db.Set<WorkOrderTrialMovement>().Where(x=>x.PartId==partId).ToListAsync();
        decimal Sum(string k)=>m.Where(x=>x.Kind==k).Sum(x=>x.Quantity);
        return new(Sum("Issue"),Sum("Use"),Sum("ReturnGood")+Sum("ReturnQuarantine"),Sum("Waste"),Sum("ReturnRequested")-Sum("ReturnGood")-Sum("ReturnQuarantine"));
    }
    // Caller holds the company lock and owns the surrounding transaction and audit.
    public static async Task<Guid> Move(AppDbContext db,AccessScope scope,DateTime now,Guid partId,Guid warehouse,Guid item,string action,decimal qty,decimal price,Guid? source,bool good,decimal approved,decimal reserved)
    {
        if(action is "Supply" or "Reserve" or "Release" or "Issue" && source is not null)throw new ApiError(400,"WO_SOURCE_INVALID");
        var stock=await Stock(db,scope,warehouse,item,qty);var balance=await Balance(db,partId);decimal cost=0,totalCost=0;
        if(action=="Supply")
        {
            if(price<0||price>1000000||decimal.Round(price,4)!=price)throw new ApiError(400,"VALIDATION_FAILED");
            stock.OnHand+=qty;stock.Value+=qty*price;cost=price;totalCost=qty*price;
        }
        else if(action=="Reserve")
        {
            if(qty>approved-balance.Issued-reserved||qty>stock.OnHand-stock.Reserved)throw new ApiError(409,"WO_STOCK_LIMIT");
            stock.Reserved+=qty;
        }
        else if(action=="Release")
        {
            if(qty>reserved)throw new ApiError(409,"WO_STOCK_LIMIT");stock.Reserved-=qty;
        }
        else if(action=="Issue")
        {
            if(qty>reserved||balance.Issued+qty>approved||stock.OnHand<qty)throw new ApiError(409,"WO_STOCK_LIMIT");
            totalCost=stock.OnHand==qty?stock.Value:decimal.Round(stock.Value*qty/stock.OnHand,8,MidpointRounding.ToEven);
            cost=decimal.Round(totalCost/qty,8,MidpointRounding.ToEven);
            stock.Value-=totalCost;stock.OnHand-=qty;stock.Reserved-=qty;
        }
        else
        {
            var origin=await db.Set<WorkOrderTrialMovement>().SingleOrDefaultAsync(x=>x.Id==source&&x.PartId==partId);
            if(origin is null)throw new ApiError(400,"WO_SOURCE_INVALID");
            if(action=="AcceptReturn")
            {
                if(origin.Kind!="ReturnRequested"||await db.Set<WorkOrderTrialMovement>().AnyAsync(x=>x.SourceId==origin.Id)||qty!=origin.Quantity)throw new ApiError(409,"WO_STOCK_LIMIT");
                cost=origin.UnitCost;totalCost=origin.TotalCost;if(good){stock.OnHand+=qty;stock.Value+=totalCost;}
            }
            else
            {
                if(origin.Kind!="Issue")throw new ApiError(400,"WO_SOURCE_INVALID");
                var children=await db.Set<WorkOrderTrialMovement>().Where(x=>x.SourceId==origin.Id).ToListAsync();var used=children.Sum(x=>x.Quantity);
                if(used+qty>origin.Quantity)throw new ApiError(409,"WO_STOCK_LIMIT");cost=origin.UnitCost;
                // Allocate the final residual to the last disposition; partial returns cannot create value.
                var remaining=origin.TotalCost-children.Sum(x=>x.TotalCost);
                totalCost=used+qty==origin.Quantity?remaining:Math.Min(remaining,decimal.Round(origin.TotalCost*qty/origin.Quantity,8,MidpointRounding.ToEven));
            }
        }
        var kind=action switch{"Supply"=>"Receipt","Return"=>"ReturnRequested","AcceptReturn"=>good?"ReturnGood":"ReturnQuarantine",_=>action};
        var movement=new WorkOrderTrialMovement{StockId=stock.Id,PartId=partId,SourceId=source,Kind=kind,Quantity=qty,UnitCost=cost,TotalCost=totalCost,ActorId=scope.User.Id,OccurredUtc=now};db.Add(movement);return movement.Id;
    }
}
