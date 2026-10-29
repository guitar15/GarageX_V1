// File role: Spreadsheet template, preview, permission and atomic import integration checks.
using System.Net;
using System.Text.Json;
using ClosedXML.Excel;
using GarageX.Api.Modules.Crm;
using GarageX.Api.Modules.Hr;
using GarageX.Api.Modules.Inventory;
using GarageX.Api.Modules.Purchasing;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class MasterImportTests
{
    [DatabaseFact]
    public async Task Remaining_safe_master_templates_create_drafts_with_owner_references()
    {
        await using var app=await SecurityApp.Create();
        using var catalog=JsonDocument.Parse(await app.Admin.GetStringAsync("/api/import/master/templates"));
        Assert.Equal(20,catalog.RootElement.GetArrayLength());
        var cases=new (string Key,string[] Headers,string[] Values)[]{
            ("vehicleTypes.v1",["Code","Name"],["SUV","SUV"]),
            ("energyTypes.v1",["Code","Name"],["EV","Electric"]),
            ("departments.v1",["Code","Name"],["SERVICE","Service"]),
            ("positions.v1",["Code","Name","DepartmentCode"],["TECH","Technician","SERVICE"]),
            ("skills.v1",["Code","Name","Description"],["QC","Quality check","Inspection"]),
            ("units.v1",["Code","Name","DecimalPlaces"],["EA","Each","0"]),
            ("items.v1",["Code","Name","BaseUnitCode","QuantityScale","TrackingMode"],["FILTER","Oil filter","EA","0","Lot"]),
            ("warehouses.v1",["Code","Name","Location"],["MAIN","Main store","Bangkok"]),
            ("bins.v1",["Code","Name","WarehouseCode"],["SHELF1","Shelf 1","MAIN"]),
            ("service.v1",["Code","Name","UnitCode","StandardHours","Description","Reason"],["OIL","Oil service","JOB","1.5000","","Catalog import"]),
            ("calendars.v1",["Code","Name","TimeZone","EffectiveFrom","EffectiveTo"],["WORK2026","Work calendar","Asia/Bangkok","2026-01-01","2027-01-01"]),
            ("calendarDays.v1",["Code","Name","CalendarCode","Day","DayKind","Reason"],["HOLIDAY","Holiday","WORK2026","2026-12-31","Holiday","Year end"]),
            ("shifts.v1",["Code","Name","CalendarCode","StartTime","EndTime","BreakMinutes"],["DAY","Day shift","WORK2026","08:00","17:00","60"])
        };
        var missing=MakeFile("positions.v1",["Code","Name","DepartmentCode"],["BAD","Bad","MISSING"]);
        using(var response=await Upload(app,"preview","positions.v1",missing))
        {
            using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.False(json.RootElement.GetProperty("canConfirm").GetBoolean());
            Assert.Contains("DEPARTMENT_NOT_FOUND",json.RootElement.GetProperty("rows")[0].GetProperty("errors").ToString());
        }
        foreach(var (key,headers,values) in cases)
        {
            var bytes=MakeFile(key,headers,values);
            string hash;
            using(var preview=await Upload(app,"preview",key,bytes))
            {
                Assert.Equal(HttpStatusCode.OK,preview.StatusCode);
                using var json=JsonDocument.Parse(await preview.Content.ReadAsStringAsync());
                Assert.True(json.RootElement.GetProperty("canConfirm").GetBoolean(),key+": "+json.RootElement.GetProperty("rows")[0].GetProperty("errors"));
                hash=json.RootElement.GetProperty("hash").GetString()!;
            }
            using var saved=await Upload(app,"confirm",key,bytes,hash);
            Assert.Equal(HttpStatusCode.OK,saved.StatusCode);
        }
        await using var db=app.Context();
        Assert.Equal(1,await db.Set<VehicleType>().CountAsync());
        Assert.Equal(1,await db.Set<EnergyType>().CountAsync());
        Assert.Equal(1,await db.Set<Department>().CountAsync());
        Assert.Equal(1,await db.Set<Item>().CountAsync(x=>x.TrackingMode=="Lot"));
        Assert.Equal(1,await db.Set<StorageBin>().CountAsync(x=>x.BranchId==app.BranchId));
        Assert.Equal(1,await db.Set<ServiceDefinition>().CountAsync(x=>!x.Enabled));
        Assert.Equal(1,await db.Set<CalendarDay>().CountAsync(x=>x.DayKind=="Holiday"));
    }

    [DatabaseFact]
    public async Task Customer_supplier_contact_and_conversion_templates_keep_owner_guards()
    {
        await using var app=await SecurityApp.Create();
        var cases=new (string Key,string[] Headers,string[] Values)[]{
            ("customer.v1",["Code","Name","CustomerType","LegalName","Phone","Email"],["CUST-1","Example customer","Individual","",""," "]),
            ("supplierTerms.v1",["Code","Name","DueDays","Currency","EffectiveFrom","EffectiveTo"],["NET30","Net 30","30","THB","2026-01-01","2027-01-01"]),
            ("suppliers.v1",["Code","Name","PartyType","ContactName","Phone","Email","Address","TermCode"],["SUP-1","Example supplier","Organization","","","","","NET30"]),
            ("units.v1",["Code","Name","DecimalPlaces"],["EA","Each","0"]),
            ("units.v1",["Code","Name","DecimalPlaces"],["BOX","Box","0"]),
            ("items.v1",["Code","Name","BaseUnitCode","QuantityScale","TrackingMode"],["PART","Example part","EA","0","None"]),
            ("conversions.v1",["Code","Name","ItemCode","FromUnitCode","BaseUnitCode","Factor","EffectiveFrom","EffectiveTo"],["BOX-EA","Box to each","PART","BOX","EA","10.0000","2026-01-01","2027-01-01"])
        };
        foreach(var (key,headers,values) in cases)
        {
            var bytes=MakeFile(key,headers,values);
            string hash;
            using(var preview=await Upload(app,"preview",key,bytes))
            {
                Assert.Equal(HttpStatusCode.OK,preview.StatusCode);
                using var json=JsonDocument.Parse(await preview.Content.ReadAsStringAsync());
                Assert.True(json.RootElement.GetProperty("canConfirm").GetBoolean(),key+": "+json.RootElement.GetProperty("rows")[0].GetProperty("errors"));
                hash=json.RootElement.GetProperty("hash").GetString()!;
            }
            Assert.Equal(HttpStatusCode.OK,(await Upload(app,"confirm",key,bytes,hash)).StatusCode);
        }
        Assert.Equal(HttpStatusCode.Created,(await app.Send(app.Admin,"/api/crm/customers",new {code="ACTIVE",name="Active example",customerType="Individual",legalName="",phone="",email="",active=true,version=0})).StatusCode);
        var contact=MakeFile("contacts.v1",["Code","Name","CustomerCode","Purpose","Phone","Email","ValidFrom","ValidTo"],["CONTACT-1","Service contact","ACTIVE","Service","","","2026-01-01","2027-01-01"]);
        string token;
        using(var preview=await Upload(app,"preview","contacts.v1",contact))
        {
            using var json=JsonDocument.Parse(await preview.Content.ReadAsStringAsync());
            Assert.True(json.RootElement.GetProperty("canConfirm").GetBoolean());
            token=json.RootElement.GetProperty("hash").GetString()!;
        }
        Assert.Equal(HttpStatusCode.OK,(await Upload(app,"confirm","contacts.v1",contact,token)).StatusCode);
        await using var db=app.Context();
        Assert.Equal(1,await db.Set<Customer>().CountAsync(x=>x.Code=="CUST-1"&&!x.Active));
        Assert.Equal(1,await db.Set<CustomerContact>().CountAsync(x=>x.Code=="CONTACT-1"));
        Assert.Equal(1,await db.Set<Supplier>().CountAsync(x=>x.Code=="SUP-1"));
        Assert.Equal(1,await db.Set<ItemUnitConversion>().CountAsync(x=>x.Code=="BOX-EA"));
    }

    [DatabaseFact]
    public async Task Brand_and_model_templates_preview_and_create_only_scoped_drafts()
    {
        await using var app = await SecurityApp.Create();
        var (_, viewer) = await app.AddUser("viewer");
        using (viewer)
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await viewer.GetAsync("/api/import/master/templates")).StatusCode);
        }
        var template = await app.Admin.GetAsync("/api/import/master/templates/brands.v1/download");
        Assert.Equal(HttpStatusCode.OK, template.StatusCode);
        using (var workbook = new XLWorkbook(new MemoryStream(await template.Content.ReadAsByteArrayAsync())))
        {
            Assert.Equal("brands.v1", workbook.Worksheet("Manifest").Cell(1, 2).GetString());
            Assert.Equal("Code", workbook.Worksheet("Data").Cell(1, 1).GetString());
        }
        var invalid = MakeFile("brands.v1", ["Code", "Name"], ["BRAND-A", "First"], ["brand-a", "Duplicate"]);
        string invalidHash;
        using (var response = await Upload(app, "preview", "brands.v1", invalid))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.False(json.RootElement.GetProperty("canConfirm").GetBoolean());
            Assert.Contains("DUPLICATE_IN_FILE", json.RootElement.GetProperty("rows")[1].GetProperty("errors").ToString());
            invalidHash=json.RootElement.GetProperty("hash").GetString()!;
        }
        Assert.Equal(HttpStatusCode.Conflict,(await Upload(app,"confirm","brands.v1",invalid,invalidHash)).StatusCode);
        var brands = MakeFile("brands.v1", ["Code", "Name"], ["BRAND-A", "First"]);
        string hash;
        using (var response = await Upload(app, "preview", "brands.v1", brands))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.True(json.RootElement.GetProperty("canConfirm").GetBoolean());
            hash = json.RootElement.GetProperty("hash").GetString()!;
        }
        await using (var db = app.Context()) Assert.Equal(0, await db.Set<VehicleBrand>().CountAsync());
        Assert.Equal(HttpStatusCode.Conflict, (await Upload(app, "confirm", "brands.v1", brands, new string('0', 64))).StatusCode);
        using (var response = await Upload(app, "confirm", "brands.v1", brands, hash)) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var models = MakeFile("vehicleModels.v1", ["Code", "Name", "BrandCode"], ["MODEL-A", "Example model", "BRAND-A"]);
        using (var response = await Upload(app, "preview", "vehicleModels.v1", models))
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.True(json.RootElement.GetProperty("canConfirm").GetBoolean());
            hash = json.RootElement.GetProperty("hash").GetString()!;
        }
        Assert.Equal(HttpStatusCode.OK, (await Upload(app, "confirm", "vehicleModels.v1", models, hash)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Upload(app, "confirm", "vehicleModels.v1", models, hash)).StatusCode);
        await using (var db = app.Context())
        {
            Assert.Equal(1, await db.Set<VehicleBrand>().CountAsync(x => x.CompanyId == app.CompanyId && !x.Archived));
            Assert.Equal(1, await db.Set<VehicleModel>().CountAsync(x => x.CompanyId == app.CompanyId && !x.Archived));
        }
    }

    private static byte[] MakeFile(string key, string[] headers, params string[][] rows)
    {
        using var workbook = new XLWorkbook();
        var manifest = workbook.AddWorksheet("Manifest");
        manifest.Cell(1, 1).Value = "TemplateKey"; manifest.Cell(1, 2).Value = key;
        manifest.Cell(2, 1).Value = "SchemaVersion"; manifest.Cell(2, 2).Value = 1;
        var data = workbook.AddWorksheet("Data");
        for (var col = 0; col < headers.Length; col++) data.Cell(1, col + 1).Value = headers[col];
        for (var row = 0; row < rows.Length; row++) for (var col = 0; col < headers.Length; col++) data.Cell(row + 2, col + 1).Value = rows[row][col];
        using var stream = new MemoryStream(); workbook.SaveAs(stream); return stream.ToArray();
    }
    private static async Task<HttpResponseMessage> Upload(SecurityApp app, string action, string key, byte[] bytes, string? hash = null)
    {
        using var csrf = JsonDocument.Parse(await app.Admin.GetStringAsync("/api/auth/csrf"));
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(key), "templateKey");
        if (hash is not null) form.Add(new StringContent(hash), "previewHash");
        form.Add(new ByteArrayContent(bytes), "file", key + ".xlsx");
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/import/master/" + action) { Content = form };
        request.Headers.Add("X-CSRF-TOKEN", csrf.RootElement.GetProperty("token").GetString());
        return await app.Admin.SendAsync(request);
    }
}
