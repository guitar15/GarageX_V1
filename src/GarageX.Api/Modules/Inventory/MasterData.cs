// File role: Item, unit, warehouse, bin and conversion draft catalogs.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Inventory;

public sealed class UnitOfMeasure : DraftRecord
{
    public int DecimalPlaces { get; set; }
}
public sealed record UnitOfMeasureInput(string Code, string Name, int Version, int DecimalPlaces) : IDraftInput;

public sealed class Item : DraftRecord
{
    public Guid BaseUnitId { get; set; }
    public int QuantityScale { get; set; }
    public string TrackingMode { get; set; } = "";
}
public sealed record ItemInput(string Code, string Name, int Version, Guid BaseUnitId, int QuantityScale, string TrackingMode) : IDraftInput;

public sealed class ItemUnitConversion : DraftRecord
{
    public Guid ItemId { get; set; }
    public Guid FromUnitId { get; set; }
    public Guid BaseUnitId { get; set; }
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Factor { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record ItemUnitConversionInput(string Code, string Name, int Version, Guid ItemId, Guid FromUnitId, Guid BaseUnitId, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Factor, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public sealed class Warehouse : DraftRecord, IBranchDraft
{
    public Guid BranchId { get; set; }
    public string Location { get; set; } = "";
}
public sealed record WarehouseInput(string Code, string Name, int Version, string Location) : IDraftInput;

public sealed class StorageBin : DraftRecord, IBranchDraft
{
    public Guid BranchId { get; set; }
    public Guid WarehouseId { get; set; }
}
public sealed record StorageBinInput(string Code, string Name, int Version, Guid WarehouseId) : IDraftInput;

public static class InventoryMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {

        model.ConfigureDraft<UnitOfMeasure>("InventoryUnitOfMeasureDrafts", true);
        model.ConfigureDraft<Item>("InventoryItemDrafts", true);
        model.Entity<GarageX.Api.Modules.Inventory.UnitOfMeasure>().HasAlternateKey("CompanyId","Id");
        model.Entity<Item>().HasOne<GarageX.Api.Modules.Inventory.UnitOfMeasure>().WithMany().HasForeignKey("CompanyId","BaseUnitId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<Item>().Property(x=>x.TrackingMode).HasMaxLength(32);
        model.ConfigureDraft<ItemUnitConversion>("InventoryItemUnitConversionDrafts", true);
        model.Entity<GarageX.Api.Modules.Inventory.Item>().HasAlternateKey("CompanyId","Id");
        model.Entity<ItemUnitConversion>().HasOne<GarageX.Api.Modules.Inventory.Item>().WithMany().HasForeignKey("CompanyId","ItemId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<GarageX.Api.Modules.Inventory.UnitOfMeasure>().HasAlternateKey("CompanyId","Id");
        model.Entity<ItemUnitConversion>().HasOne<GarageX.Api.Modules.Inventory.UnitOfMeasure>().WithMany().HasForeignKey("CompanyId","FromUnitId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<GarageX.Api.Modules.Inventory.UnitOfMeasure>().HasAlternateKey("CompanyId","Id");
        model.Entity<ItemUnitConversion>().HasOne<GarageX.Api.Modules.Inventory.UnitOfMeasure>().WithMany().HasForeignKey("CompanyId","BaseUnitId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<ItemUnitConversion>().Property(x=>x.Factor).HasPrecision(18,4);
        model.ConfigureDraft<Warehouse>("InventoryWarehouseDrafts", false);
        model.Entity<Warehouse>().Property(x=>x.Location).HasMaxLength(300);
        model.ConfigureDraft<StorageBin>("InventoryStorageBinDrafts", false);
        model.Entity<GarageX.Api.Modules.Inventory.Warehouse>().HasAlternateKey("CompanyId","BranchId","Id");
        model.Entity<StorageBin>().HasOne<GarageX.Api.Modules.Inventory.Warehouse>().WithMany().HasForeignKey("CompanyId","BranchId","WarehouseId").HasPrincipalKey("CompanyId","BranchId","Id").OnDelete(DeleteBehavior.Restrict);
        StockCounts.Configure(model);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        StockCounts.Map(app);
        app.MapDraftEndpoints<UnitOfMeasure,UnitOfMeasureInput>("/api/inventory/masters/units",true,
            i=> (i.DecimalPlaces >= 0 && i.DecimalPlaces <= 4),
            (e,i)=>{e.DecimalPlaces=i.DecimalPlaces;},
            validateReferences:null,
            validateChange:(e,i)=>e.DecimalPlaces==i.DecimalPlaces,
            canArchive:async(db,scope,e)=>!await db.Set<GarageX.Api.Modules.Inventory.Item>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.BaseUnitId==e.Id && !x.Archived) && !await db.Set<GarageX.Api.Modules.Inventory.ItemUnitConversion>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.FromUnitId==e.Id && !x.Archived) && !await db.Set<GarageX.Api.Modules.Inventory.ItemUnitConversion>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.BaseUnitId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"units");
        app.MapDraftEndpoints<Item,ItemInput>("/api/inventory/masters/items",true,
            i=> (i.BaseUnitId != Guid.Empty) && (i.QuantityScale >= 0 && i.QuantityScale <= 4) && (i.TrackingMode is "None" or "Lot" or "Serial") && (i.TrackingMode != "Serial" || i.QuantityScale == 0),
            (e,i)=>{e.BaseUnitId=i.BaseUnitId;e.QuantityScale=i.QuantityScale;e.TrackingMode=i.TrackingMode.Trim();},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Inventory.UnitOfMeasure>().AnyAsync(x=>x.Id==i.BaseUnitId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<UnitOfMeasure>().AnyAsync(x=>x.Id==i.BaseUnitId&&x.CompanyId==scope.User.CompanyId&&!x.Archived&&x.DecimalPlaces>=i.QuantityScale),
            validateChange:(e,i)=>e.BaseUnitId == i.BaseUnitId && e.TrackingMode == i.TrackingMode && e.QuantityScale == i.QuantityScale,
            canArchive:async(db,scope,e)=>!await db.Set<WorkOrderTrialStock>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.ItemId==e.Id) && !await db.Set<GarageX.Api.Modules.WorkOrders.WorkOrderPartsRequest>().AnyAsync(x=>x.ItemId==e.Id) && !await db.Set<GarageX.Api.Modules.Inventory.ItemUnitConversion>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.ItemId==e.Id && !x.Archived) && !await db.Set<GarageX.Api.Modules.Cms.PromotionDraft>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.ItemId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"items");
        app.MapDraftEndpoints<ItemUnitConversion,ItemUnitConversionInput>("/api/inventory/masters/conversions",true,
            i=> (i.ItemId != Guid.Empty) && (i.FromUnitId != Guid.Empty) && (i.BaseUnitId != Guid.Empty) && (i.Factor >= 0 && i.Factor <= 99999999999999.9999m && decimal.Round(i.Factor,4)==i.Factor) && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.Factor > 0 && i.FromUnitId != i.BaseUnitId && i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.ItemId=i.ItemId;e.FromUnitId=i.FromUnitId;e.BaseUnitId=i.BaseUnitId;e.Factor=i.Factor;e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Inventory.Item>().AnyAsync(x=>x.Id==i.ItemId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<GarageX.Api.Modules.Inventory.UnitOfMeasure>().AnyAsync(x=>x.Id==i.FromUnitId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<GarageX.Api.Modules.Inventory.UnitOfMeasure>().AnyAsync(x=>x.Id==i.BaseUnitId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<Item>().AnyAsync(x=>x.Id==i.ItemId&&x.CompanyId==scope.User.CompanyId&&!x.Archived&&x.BaseUnitId==i.BaseUnitId),
            validateChange:(e,i)=>e.ItemId == i.ItemId && e.FromUnitId == i.FromUnitId && e.BaseUnitId == i.BaseUnitId,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"conversions");
        app.MapDraftEndpoints<Warehouse,WarehouseInput>("/api/inventory/masters/warehouses",false,
            i=> (i.Location is not null && i.Location.Length <= 300 && !string.IsNullOrWhiteSpace(i.Location)),
            (e,i)=>{e.Location=i.Location.Trim();},
            validateReferences:null,
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<WorkOrderTrialStock>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.WarehouseId==e.Id) && !await db.Set<GarageX.Api.Modules.Inventory.StorageBin>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.WarehouseId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"warehouses");
        app.MapDraftEndpoints<StorageBin,StorageBinInput>("/api/inventory/masters/bins",false,
            i=> (i.WarehouseId != Guid.Empty),
            (e,i)=>{e.WarehouseId=i.WarehouseId;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Inventory.Warehouse>().AnyAsync(x=>x.Id==i.WarehouseId && x.CompanyId==scope.User.CompanyId && !x.Archived && x.BranchId==scope.BranchId),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"bins");
    }
}

