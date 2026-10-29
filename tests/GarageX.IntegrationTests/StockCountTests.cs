// File role: Stock-count observation and no-adjustment integration checks.
using System.Net;
using System.Text.Json;
using GarageX.Api.Modules.Inventory;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;
public sealed class StockCountTests
{
    [DatabaseFact]
    public async Task Counts_validate_scope_precision_and_tracking_preserve_snapshots_and_replay_once()
    {
        await using var app=await SecurityApp.Create();
        Guid itemId,warehouseId,binId,foreignBin,otherBranch;
        await using(var db=app.Context())
        {
            var unit=new UnitOfMeasure{CompanyId=app.CompanyId,Code="EA",Name="Each",DecimalPlaces=0};
            var item=new Item{CompanyId=app.CompanyId,Code="FILTER",Name="Filter",BaseUnitId=unit.Id,QuantityScale=0,TrackingMode="None"};
            var warehouse=new Warehouse{CompanyId=app.CompanyId,BranchId=app.BranchId,Code="WH",Name="Warehouse",Location="Test"};
            var bin=new StorageBin{CompanyId=app.CompanyId,BranchId=app.BranchId,Code="A",Name="Bin A",WarehouseId=warehouse.Id};
            var branch=new BranchRecord{CompanyId=app.CompanyId,Code="OTHER",Name="Other"};
            var other=new Warehouse{CompanyId=app.CompanyId,BranchId=branch.Id,Code="WH2",Name="Foreign",Location="Test"};
            var otherBin=new StorageBin{CompanyId=app.CompanyId,BranchId=branch.Id,Code="B",Name="Bin B",WarehouseId=other.Id};
            db.AddRange(unit,item,warehouse,bin,branch,other,otherBin);await db.SaveChangesAsync();
            itemId=item.Id;warehouseId=warehouse.Id;binId=bin.Id;foreignBin=otherBin.Id;otherBranch=branch.Id;
        }
        const string path="/api/inventory/count-observations";
        var input=new StockCountInput(Guid.NewGuid(),warehouseId,binId,itemId,0,"SHEET-001","Synthetic count",app.Clock.GetUtcNow().ToString("O"));
        foreach(var bad in new[]{input with{Quantity=-1},input with{Quantity=0.5m},input with{BinId=foreignBin},input with{ItemId=Guid.NewGuid()},input with{Reference=""},input with{CountedAt="0001-01-01T00:00:00Z"},input with{CountedAt=app.Clock.GetUtcNow().AddMinutes(1).ToString("O")}})
            Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,bad)).StatusCode);
        var (_,viewer)=await app.AddUser("count-reader");using(viewer){Assert.Equal(HttpStatusCode.Forbidden,(await app.Send(viewer,path,input)).StatusCode);Assert.Equal(HttpStatusCode.OK,(await viewer.GetAsync(path)).StatusCode);}
        var concurrent=await Task.WhenAll(Enumerable.Range(0,2).Select(_=>app.Send(app.Admin,path,input)));
        foreach(var r in concurrent){Assert.Equal(HttpStatusCode.OK,r.StatusCode);using var j=JsonDocument.Parse(await r.Content.ReadAsStringAsync());Assert.False(j.RootElement.GetProperty("stockAdjusted").GetBoolean());Assert.Equal(0m,decimal.Parse(j.RootElement.GetProperty("observation").GetProperty("quantity").GetString()!,System.Globalization.CultureInfo.InvariantCulture));}
        Assert.Equal(HttpStatusCode.Conflict,(await app.Send(app.Admin,path,input with{Quantity=1})).StatusCode);
        await using(var db=app.Context()){
            var item=await db.Set<Item>().SingleAsync();item.Name="Renamed";item.TrackingMode="Serial";await db.SaveChangesAsync();
            var observed=Assert.Single(await db.Set<StockCountObservation>().ToListAsync());Assert.Equal("Filter",observed.ItemName);Assert.Equal(app.AdminId,observed.RecordedBy);
        }
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input with{RequestId=Guid.NewGuid()})).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await app.Send(app.Admin,path,input)).StatusCode);
        app.Admin.DefaultRequestHeaders.Remove("X-Branch-Id");app.Admin.DefaultRequestHeaders.Add("X-Branch-Id",otherBranch.ToString());
        using(var list=JsonDocument.Parse(await app.Admin.GetStringAsync(path)))Assert.Equal(0,list.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.BadRequest,(await app.Send(app.Admin,path,input)).StatusCode);
        using var anonymous=app.Client();Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync(path)).StatusCode);
    }
}
