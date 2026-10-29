// File role: Typed spreadsheet download, read-only preview and atomic draft import.
using System.IO.Compression;
using System.Security.Cryptography;
using ClosedXML.Excel;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Crm;
using GarageX.Api.Modules.Hr;
using GarageX.Api.Modules.Inventory;
using GarageX.Api.Modules.Purchasing;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Import;

public static class MasterImport
{
    // Limit each import to a small, reviewable workbook and an atomic batch of at most 100 records.
    private const int MaxFileBytes = 60_000;
    private const int MaxRows = 100;
    private sealed record Template(string Key, string Owner, string Permission, bool BranchScoped, string[] Columns);
    private static readonly Template[] Templates = [
        new("brands.v1", "CRM", "brands", false, ["Code", "Name"]),
        new("vehicleModels.v1", "CRM", "vehicleModels", false, ["Code", "Name", "BrandCode"]),
        new("vehicleTypes.v1", "CRM", "vehicleTypes", false, ["Code", "Name"]),
        new("energyTypes.v1", "CRM", "energyTypes", false, ["Code", "Name"]),
        new("departments.v1", "HR", "departments", false, ["Code", "Name"]),
        new("positions.v1", "HR", "positions", false, ["Code", "Name", "DepartmentCode"]),
        new("skills.v1", "HR", "skills", false, ["Code", "Name", "Description"]),
        new("units.v1", "Inventory", "units", false, ["Code", "Name", "DecimalPlaces"]),
        new("items.v1", "Inventory", "items", false, ["Code", "Name", "BaseUnitCode", "QuantityScale", "TrackingMode"]),
        new("warehouses.v1", "Inventory", "warehouses", true, ["Code", "Name", "Location"]),
        new("bins.v1", "Inventory", "bins", true, ["Code", "Name", "WarehouseCode"]),
        new("service.v1", "Service", "services", false, ["Code", "Name", "UnitCode", "StandardHours", "Description", "Reason"]),
        new("customer.v1", "CRM", "customers", false, ["Code", "Name", "CustomerType", "LegalName", "Phone", "Email"]),
        new("contacts.v1", "CRM", "contacts", false, ["Code", "Name", "CustomerCode", "Purpose", "Phone", "Email", "ValidFrom", "ValidTo"]),
        new("supplierTerms.v1", "Purchasing", "supplierTerms", false, ["Code", "Name", "DueDays", "Currency", "EffectiveFrom", "EffectiveTo"]),
        new("suppliers.v1", "Purchasing", "suppliers", false, ["Code", "Name", "PartyType", "ContactName", "Phone", "Email", "Address", "TermCode"]),
        new("conversions.v1", "Inventory", "conversions", false, ["Code", "Name", "ItemCode", "FromUnitCode", "BaseUnitCode", "Factor", "EffectiveFrom", "EffectiveTo"]),
        new("calendars.v1", "HR", "calendars", false, ["Code", "Name", "TimeZone", "EffectiveFrom", "EffectiveTo"]),
        new("calendarDays.v1", "HR", "calendarDays", false, ["Code", "Name", "CalendarCode", "Day", "DayKind", "Reason"]),
        new("shifts.v1", "HR", "shifts", false, ["Code", "Name", "CalendarCode", "StartTime", "EndTime", "BreakMinutes"])
    ];
    private sealed record Row(int ExcelRow, string Code, string Name, Dictionary<string,string> Values, string[] Errors)
    {
        // Read a column by its template header; missing optional values become empty text.
        public string Value(string key) => Values.GetValueOrDefault(key, "");
    }

    /// <summary>Register the template catalog, workbook download, read-only preview, and atomic confirmation endpoints.</summary>
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/import/master").RequireAuthorization();
        // Catalog: return only the supported typed schemas after checking company-admin access.
        group.MapGet("/templates", async (HttpContext http, ScopeService scopes) =>
        {
            await scopes.Require(http, companyAdmin: true);
            return Results.Ok(Templates.Select(x => new { key=x.Key, owner=x.Owner, columns=x.Columns, permission=x.Permission+".write", scope=x.BranchScoped?"Branch":"Company", mode="AtomicBatch", maxRows=MaxRows }));
        });
        // Download: generate an exact two-sheet workbook with text-formatted data columns.
        group.MapGet("/templates/{key}/download", async (string key, HttpContext http, ScopeService scopes) =>
        {
            var template=Find(key);
            if (template is null) return ApiError.Result(404, "TEMPLATE_NOT_FOUND");
            var scope = await scopes.Require(http, companyAdmin: true, permission: template.Permission+".read");
            _ = scope;
            var headers = template.Columns;
            using var workbook = new XLWorkbook();
            var manifest = workbook.AddWorksheet("Manifest");
            manifest.Cell(1, 1).Value = "TemplateKey"; manifest.Cell(1, 2).Value = key;
            manifest.Cell(2, 1).Value = "SchemaVersion"; manifest.Cell(2, 2).Value = 1;
            var data = workbook.AddWorksheet("Data");
            for (var i = 0; i < headers.Length; i++) { data.Cell(1, i + 1).Value = headers[i]; data.Column(i + 1).Style.NumberFormat.Format = "@"; }
            using var stream = new MemoryStream(); workbook.SaveAs(stream);
            return Results.File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", key + ".xlsx");
        });
        // Preview: validate each row and return errors without writing business records.
        group.MapPost("/preview", async (HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var result = await ParseAndValidate(http, db, scopes, write: false);
            return result.Error ?? Results.Ok(new { result.Key, result.Hash, canConfirm = result.Rows.All(x => x.Errors.Length == 0), rows = result.Rows.Select(x => new { x.ExcelRow, x.Code, x.Name, values=x.Values, x.Errors }) });
        }).DisableAntiforgery();
        // Confirm: lock the company, revalidate the uploaded bytes and scope, then commit all drafts with an audit entry.
        group.MapPost("/confirm", async (HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync();
            await scopes.LockCompany(http);
            var result = await ParseAndValidate(http, db, scopes, write: true);
            if (result.Error is not null) return result.Error;
            var token = http.Request.Form["previewHash"].ToString();
            if (string.IsNullOrWhiteSpace(token) || !CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(token), System.Text.Encoding.ASCII.GetBytes(result.Hash))) return ApiError.Result(409, "PREVIEW_CHANGED");
            if (result.Rows.Any(x => x.Errors.Length > 0)) return ApiError.Result(409, "PREVIEW_CHANGED");
            var scope = result.Scope!;
            foreach (var row in result.Rows) await AddDraft(db,scope,result.Key,row,sessions.Now);
            var sensitive=result.Key is "customer.v1" or "contacts.v1" or "suppliers.v1";
            sessions.Audit(scope.User, "Import.MasterRecordsCreated", result.Key, Find(result.Key)!.BranchScoped?scope.BranchId:null,
                System.Text.Json.JsonSerializer.Serialize(new { result.Key, count = result.Rows.Count, result.Hash, codes=sensitive?null:result.Rows.Select(x=>x.Code).ToArray(), serviceReasons=result.Key=="service.v1"?result.Rows.Select(x=>new{x.Code,reason=x.Value("Reason")}).ToArray():null }));
            await db.SaveChangesAsync(); await transaction.CommitAsync();
            return Results.Ok(new { created = result.Rows.Count, templateKey = result.Key, status = result.Key switch { "customer.v1"=>"Inactive", "service.v1"=>"Disabled", _=>"Draft" }, hash = result.Hash });
        }).DisableAntiforgery();
    }

    /// <summary>Resolve a versioned template key from the allowlisted catalog.</summary>
    private static Template? Find(string key) => Templates.SingleOrDefault(x=>x.Key==key);

    private sealed record CheckedFile(string Key, string Hash, List<Row> Rows, AccessScope? Scope, IResult? Error);
    /// <summary>Check authorization, workbook structure and cell safety, then collect scoped row errors and a preview hash.</summary>
    private static async Task<CheckedFile> ParseAndValidate(HttpContext http, AppDbContext db, ScopeService scopes, bool write)
    {
        var empty = new List<Row>();
        var form = await http.Request.ReadFormAsync();
        var key = form["templateKey"].ToString();
        var template = Find(key);
        if (template is null) return new(key, "", empty, null, ApiError.Result(404, "TEMPLATE_NOT_FOUND"));
        var headers=template.Columns;
        var scope = await scopes.Require(http, write: write, companyAdmin: true, permission: template.Permission+(write?".write":".read"));
        var file = form.Files.GetFile("file");
        if (file is null || file.Length is < 1 or > MaxFileBytes || !file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) return new(key, "", empty, scope, ApiError.Result(400, "IMPORT_FILE_INVALID"));
        using var source = new MemoryStream(); await file.CopyToAsync(source);
        var bytes = source.ToArray();
        var context = System.Text.Encoding.UTF8.GetBytes(key+":"+scope.User.CompanyId+":"+scope.BranchId+":");
        var hash = Convert.ToHexString(SHA256.HashData(context.Concat(bytes).ToArray()));
        try
        {
            using (var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read))
            {
                if (zip.Entries.Sum(x => x.Length) > 1_000_000 || zip.Entries.Count > 100 || zip.Entries.Any(x => x.FullName.Contains("vbaProject", StringComparison.OrdinalIgnoreCase) || x.FullName.Contains("externalLinks", StringComparison.OrdinalIgnoreCase))) throw new InvalidDataException();
                foreach (var entry in zip.Entries.Where(x => x.FullName.EndsWith(".rels", StringComparison.OrdinalIgnoreCase)))
                {
                    using var reader = new StreamReader(entry.Open());
                    if ((await reader.ReadToEndAsync()).Contains("TargetMode=\"External\"", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
                }
            }
            using var workbook = new XLWorkbook(new MemoryStream(bytes));
            if (workbook.Worksheets.Count != 2 || !workbook.TryGetWorksheet("Manifest", out var manifest) || !workbook.TryGetWorksheet("Data", out var data) || manifest.Cell(1, 1).GetString() != "TemplateKey" || manifest.Cell(1, 2).GetString() != key || manifest.Cell(2, 1).GetString() != "SchemaVersion" || manifest.Cell(2, 2).GetString() != "1") throw new InvalidDataException();
            var last = data.LastRowUsed()?.RowNumber() ?? 0;
            if (last is < 2 or > MaxRows + 1 || data.LastColumnUsed()?.ColumnNumber() != headers.Length) throw new InvalidDataException();
            for (var col = 1; col <= headers.Length; col++) if (data.Cell(1, col).GetString() != headers[col - 1]) throw new InvalidDataException();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var number = 2; number <= last; number++)
            {
                var cells = Enumerable.Range(1, headers.Length).Select(col => data.Cell(number, col)).ToArray();
                var errors = new List<string>();
                if (cells.Select((cell,index)=>(cell,header:headers[index])).Any(x => x.cell.HasFormula || x.cell.HasHyperlink || x.cell.DataType != XLDataType.Text && !(Optional(key,x.header) && x.cell.IsEmpty()))) errors.Add("TEXT_ONLY_REQUIRED");
                var values=headers.Select((header,index)=>(header,value:cells[index].GetString().Trim())).ToDictionary(x=>x.header,x=>x.value);
                foreach(var header in headers.Where(x=>x.EndsWith("Code",StringComparison.Ordinal))) values[header]=values[header].ToUpperInvariant();
                var code=values["Code"];var name=values["Name"];
                if (!AuthEndpoints.ValidCode(code) || !AuthEndpoints.ValidName(name)) errors.Add("REQUIRED_OR_INVALID");
                if (!seen.Add(code)) errors.Add("DUPLICATE_IN_FILE");
                empty.Add(new(number, code, name, values, errors.ToArray()));
            }
        }
        catch (Exception error) when (error is not OperationCanceledException and not OutOfMemoryException)
        { return new(key, hash, empty, scope, ApiError.Result(400, "IMPORT_FILE_INVALID")); }
        var codes = empty.Select(x => x.Code).ToArray();
        var existing = await ExistingCodes(db,scope,template,codes);
        var existingCodes = existing.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var checkedRows=new List<Row>();
        var seenCalendarDays=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var row in empty)
        {
            var errors=row.Errors.ToList();
            if(existingCodes.Contains(row.Code))errors.Add("CODE_EXISTS");
            if(key=="calendarDays.v1"&&!seenCalendarDays.Add(row.Value("CalendarCode")+"|"+row.Value("Day")))errors.Add("CALENDAR_DAY_EXISTS");
            errors.AddRange(await ValidateRow(db,scope,key,row));
            checkedRows.Add(row with {Errors=errors.Distinct().ToArray()});
        }
        return new(key, hash, checkedRows, scope, null);
    }

    /// <summary>Find codes already used by a draft-record owner in the current company or branch.</summary>
    private static Task<string[]> Existing<T>(AppDbContext db,AccessScope scope,string[] codes,bool branchScoped=false) where T:DraftRecord
    {
        var query=db.Set<T>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&codes.Contains(x.Code));
        if(branchScoped)query=query.Where(x=>EF.Property<Guid>(x,"BranchId")==scope.BranchId);
        return query.Select(x=>x.Code).ToArrayAsync();
    }
    /// <summary>Route duplicate-code checks to the table owned by the selected template.</summary>
    private static Task<string[]> ExistingCodes(AppDbContext db,AccessScope scope,Template template,string[] codes)=>template.Key switch
    {
        "brands.v1"=>Existing<VehicleBrand>(db,scope,codes),
        "vehicleModels.v1"=>Existing<VehicleModel>(db,scope,codes),
        "vehicleTypes.v1"=>Existing<VehicleType>(db,scope,codes),
        "energyTypes.v1"=>Existing<EnergyType>(db,scope,codes),
        "departments.v1"=>Existing<Department>(db,scope,codes),
        "positions.v1"=>Existing<JobPosition>(db,scope,codes),
        "skills.v1"=>Existing<WorkSkill>(db,scope,codes),
        "units.v1"=>Existing<UnitOfMeasure>(db,scope,codes),
        "items.v1"=>Existing<Item>(db,scope,codes),
        "warehouses.v1"=>Existing<Warehouse>(db,scope,codes,true),
        "bins.v1"=>Existing<StorageBin>(db,scope,codes,true),
        "service.v1"=>db.Set<ServiceDefinition>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&codes.Contains(x.Code)).Select(x=>x.Code).ToArrayAsync(),
        "customer.v1"=>db.Set<Customer>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&codes.Contains(x.Code)).Select(x=>x.Code).ToArrayAsync(),
        "contacts.v1"=>Existing<CustomerContact>(db,scope,codes),
        "supplierTerms.v1"=>Existing<SupplierTerm>(db,scope,codes),
        "suppliers.v1"=>Existing<Supplier>(db,scope,codes),
        "conversions.v1"=>Existing<ItemUnitConversion>(db,scope,codes),
        "calendars.v1"=>Existing<WorkCalendar>(db,scope,codes),
        "calendarDays.v1"=>Existing<CalendarDay>(db,scope,codes),
        "shifts.v1"=>Existing<WorkShift>(db,scope,codes),
        _=>Task.FromResult(Array.Empty<string>())
    };
    /// <summary>Resolve a non-archived reference by code inside the authorized company or branch.</summary>
    private static async Task<Guid?> Reference<T>(AppDbContext db,AccessScope scope,string code,bool branchScoped=false) where T:DraftRecord
    {
        if(!AuthEndpoints.ValidCode(code))return null;
        var query=db.Set<T>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Code==code&&!x.Archived);
        if(branchScoped)query=query.Where(x=>EF.Property<Guid>(x,"BranchId")==scope.BranchId);
        return await query.Select(x=>(Guid?)x.Id).SingleOrDefaultAsync();
    }
    /// <summary>Accept a culture-independent whole number within the owner's permitted range.</summary>
    private static bool Int(string value,int min,int max)=>int.TryParse(value,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out var number)&&number>=min&&number<=max;
    /// <summary>Validate optional nonnegative service hours with at most four decimal places.</summary>
    private static bool Hours(string value)=>value.Length==0||decimal.TryParse(value,System.Globalization.NumberStyles.AllowDecimalPoint,System.Globalization.CultureInfo.InvariantCulture,out var number)&&number>=0&&number<10000&&decimal.Round(number,4)==number;
    /// <summary>Parse an ISO calendar date within the supported master-data year range.</summary>
    private static bool Date(string value,out DateOnly date)=>DateOnly.TryParseExact(value,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out date)&&date.Year is >=2000 and <=2200;
    /// <summary>Parse a nonnegative decimal factor without locale ambiguity or extra precision.</summary>
    private static bool Decimal4(string value,out decimal number)=>decimal.TryParse(value,System.Globalization.NumberStyles.AllowDecimalPoint,System.Globalization.CultureInfo.InvariantCulture,out number)&&number>=0&&number<=99999999999999.9999m&&decimal.Round(number,4)==number;
    /// <summary>Identify fields that may be blank instead of text in their exact template schema.</summary>
    private static bool Optional(string key,string column)=>key switch
    {
        "service.v1"=>column is "StandardHours" or "Description",
        "customer.v1"=>column is "LegalName" or "Phone" or "Email",
        "contacts.v1"=>column is "Phone" or "Email",
        "suppliers.v1"=>column is "ContactName" or "Phone" or "Email" or "Address",
        _=>false
    };
    /// <summary>Apply the selected owner's field rules and active-reference checks to one row.</summary>
    private static async Task<string[]> ValidateRow(AppDbContext db,AccessScope scope,string key,Row row)
    {
        var errors=new List<string>();
        switch(key)
        {
            case "vehicleModels.v1": if(await Reference<VehicleBrand>(db,scope,row.Value("BrandCode")) is null)errors.Add("BRAND_NOT_FOUND");break;
            case "positions.v1": if(await Reference<Department>(db,scope,row.Value("DepartmentCode")) is null)errors.Add("DEPARTMENT_NOT_FOUND");break;
            case "skills.v1": if(row.Value("Description").Length>500)errors.Add("FIELD_INVALID");break;
            case "units.v1": if(!Int(row.Value("DecimalPlaces"),0,4))errors.Add("FIELD_INVALID");break;
            case "items.v1":
                var unit=await db.Set<UnitOfMeasure>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Code==row.Value("BaseUnitCode")&&!x.Archived).SingleOrDefaultAsync();
                if(unit is null)errors.Add("UNIT_NOT_FOUND");
                if(!Int(row.Value("QuantityScale"),0,4)||row.Value("TrackingMode") is not ("None" or "Lot" or "Serial")||row.Value("TrackingMode")=="Serial"&&row.Value("QuantityScale")!="0"||unit is not null&&int.TryParse(row.Value("QuantityScale"),out var scale)&&unit.DecimalPlaces<scale)errors.Add("FIELD_INVALID");
                break;
            case "warehouses.v1": if(string.IsNullOrWhiteSpace(row.Value("Location"))||row.Value("Location").Length>300)errors.Add("FIELD_INVALID");break;
            case "bins.v1": if(await Reference<Warehouse>(db,scope,row.Value("WarehouseCode"),true) is null)errors.Add("WAREHOUSE_NOT_FOUND");break;
            case "service.v1":
                if(row.Value("UnitCode") is not ("VISIT" or "HOUR" or "JOB")||!Hours(row.Value("StandardHours"))||row.Value("Description").Length>1000||string.IsNullOrWhiteSpace(row.Value("Reason"))||row.Value("Reason").Length>500)errors.Add("FIELD_INVALID");
                break;
            case "customer.v1":
                if(!CustomerModule.Valid(new CustomerInput(row.Code,row.Value("CustomerType"),row.Name,row.Value("LegalName"),row.Value("Phone"),row.Value("Email"),false,0)))errors.Add("FIELD_INVALID");
                break;
            case "contacts.v1":
                if(await db.Set<Customer>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Code==row.Value("CustomerCode")&&x.Active).Select(x=>(Guid?)x.Id).SingleOrDefaultAsync() is null)errors.Add("CUSTOMER_NOT_FOUND");
                if(string.IsNullOrWhiteSpace(row.Value("Purpose"))||row.Value("Purpose").Length>160||row.Value("Phone").Length>32||row.Value("Email").Length>254||!MasterValidation.Phone(row.Value("Phone"))||!MasterValidation.Email(row.Value("Email"))||!Date(row.Value("ValidFrom"),out var contactFrom)||!Date(row.Value("ValidTo"),out var contactTo)||contactTo<contactFrom)errors.Add("FIELD_INVALID");
                break;
            case "supplierTerms.v1":
                if(!Int(row.Value("DueDays"),0,3650)||row.Value("Currency") is not ("THB" or "USD" or "EUR")||!Date(row.Value("EffectiveFrom"),out var termFrom)||!Date(row.Value("EffectiveTo"),out var termTo)||termTo<=termFrom)errors.Add("FIELD_INVALID");
                break;
            case "suppliers.v1":
                if(await Reference<SupplierTerm>(db,scope,row.Value("TermCode")) is null)errors.Add("TERM_NOT_FOUND");
                if(row.Value("PartyType") is not ("Individual" or "Organization")||row.Value("ContactName").Length>160||row.Value("Phone").Length>32||row.Value("Email").Length>254||row.Value("Address").Length>500||!MasterValidation.Phone(row.Value("Phone"))||!MasterValidation.Email(row.Value("Email")))errors.Add("FIELD_INVALID");
                break;
            case "conversions.v1":
                var item=await db.Set<Item>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Code==row.Value("ItemCode")&&!x.Archived).SingleOrDefaultAsync();
                var fromUnit=await Reference<UnitOfMeasure>(db,scope,row.Value("FromUnitCode"));
                var baseUnit=await Reference<UnitOfMeasure>(db,scope,row.Value("BaseUnitCode"));
                if(item is null||fromUnit is null||baseUnit is null||item.BaseUnitId!=baseUnit)errors.Add("REFERENCE_NOT_FOUND");
                if(fromUnit==baseUnit||!Decimal4(row.Value("Factor"),out var factor)||factor<=0||!Date(row.Value("EffectiveFrom"),out var conversionFrom)||!Date(row.Value("EffectiveTo"),out var conversionTo)||conversionTo<=conversionFrom)errors.Add("FIELD_INVALID");
                break;
            case "calendars.v1":
                if(row.Value("TimeZone")!="Asia/Bangkok"||!Date(row.Value("EffectiveFrom"),out var calendarFrom)||!Date(row.Value("EffectiveTo"),out var calendarTo)||calendarTo<=calendarFrom)errors.Add("FIELD_INVALID");
                break;
            case "calendarDays.v1":
                var calendar=await db.Set<WorkCalendar>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Code==row.Value("CalendarCode")&&!x.Archived).SingleOrDefaultAsync();
                if(calendar is null)errors.Add("CALENDAR_NOT_FOUND");
                if(!Date(row.Value("Day"),out var day)||row.Value("DayKind") is not ("Working" or "Holiday")||string.IsNullOrWhiteSpace(row.Value("Reason"))||row.Value("Reason").Length>500||calendar is not null&&!(day>=calendar.EffectiveFrom&&day<calendar.EffectiveTo))errors.Add("FIELD_INVALID");
                if(calendar is not null&&await db.Set<CalendarDay>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.CalendarId==calendar.Id&&x.Day==day))errors.Add("CALENDAR_DAY_EXISTS");
                break;
            case "shifts.v1":
                if(await Reference<WorkCalendar>(db,scope,row.Value("CalendarCode")) is null)errors.Add("CALENDAR_NOT_FOUND");
                if(!Int(row.Value("BreakMinutes"),0,1439)||!MasterValidation.Shift(row.Value("StartTime"),row.Value("EndTime"),int.TryParse(row.Value("BreakMinutes"),out var breaks)?breaks:0))errors.Add("FIELD_INVALID");
                break;
        }
        return errors.ToArray();
    }
    /// <summary>Stage one validated row in its owner table; the caller saves all rows in one transaction.</summary>
    private static async Task AddDraft(AppDbContext db,AccessScope scope,string key,Row row,DateTime now)
    {
        var company=scope.User.CompanyId;
        DraftRecord? draft=key switch
        {
            "brands.v1"=>new VehicleBrand(),
            "vehicleModels.v1"=>new VehicleModel{BrandId=(await Reference<VehicleBrand>(db,scope,row.Value("BrandCode")))!.Value},
            "vehicleTypes.v1"=>new VehicleType(),
            "energyTypes.v1"=>new EnergyType(),
            "departments.v1"=>new Department(),
            "positions.v1"=>new JobPosition{DepartmentId=(await Reference<Department>(db,scope,row.Value("DepartmentCode")))!.Value},
            "skills.v1"=>new WorkSkill{Description=row.Value("Description")},
            "units.v1"=>new UnitOfMeasure{DecimalPlaces=int.Parse(row.Value("DecimalPlaces"),System.Globalization.CultureInfo.InvariantCulture)},
            "items.v1"=>new Item{BaseUnitId=(await Reference<UnitOfMeasure>(db,scope,row.Value("BaseUnitCode")))!.Value,QuantityScale=int.Parse(row.Value("QuantityScale"),System.Globalization.CultureInfo.InvariantCulture),TrackingMode=row.Value("TrackingMode")},
            "warehouses.v1"=>new Warehouse{BranchId=scope.BranchId,Location=row.Value("Location")},
            "bins.v1"=>new StorageBin{BranchId=scope.BranchId,WarehouseId=(await Reference<Warehouse>(db,scope,row.Value("WarehouseCode"),true))!.Value},
            "contacts.v1"=>new CustomerContact{CustomerId=(await db.Set<Customer>().Where(x=>x.CompanyId==company&&x.Code==row.Value("CustomerCode")&&x.Active).Select(x=>x.Id).SingleAsync()),Purpose=row.Value("Purpose"),Phone=row.Value("Phone"),Email=row.Value("Email"),ValidFrom=DateOnly.ParseExact(row.Value("ValidFrom"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),ValidTo=DateOnly.ParseExact(row.Value("ValidTo"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture)},
            "supplierTerms.v1"=>new SupplierTerm{DueDays=int.Parse(row.Value("DueDays"),System.Globalization.CultureInfo.InvariantCulture),Currency=row.Value("Currency"),EffectiveFrom=DateOnly.ParseExact(row.Value("EffectiveFrom"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),EffectiveTo=DateOnly.ParseExact(row.Value("EffectiveTo"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture)},
            "suppliers.v1"=>new Supplier{PartyType=row.Value("PartyType"),ContactName=row.Value("ContactName"),Phone=row.Value("Phone"),Email=row.Value("Email"),Address=row.Value("Address"),TermId=(await Reference<SupplierTerm>(db,scope,row.Value("TermCode")))!.Value},
            "conversions.v1"=>new ItemUnitConversion{ItemId=(await Reference<Item>(db,scope,row.Value("ItemCode")))!.Value,FromUnitId=(await Reference<UnitOfMeasure>(db,scope,row.Value("FromUnitCode")))!.Value,BaseUnitId=(await Reference<UnitOfMeasure>(db,scope,row.Value("BaseUnitCode")))!.Value,Factor=decimal.Parse(row.Value("Factor"),System.Globalization.CultureInfo.InvariantCulture),EffectiveFrom=DateOnly.ParseExact(row.Value("EffectiveFrom"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),EffectiveTo=DateOnly.ParseExact(row.Value("EffectiveTo"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture)},
            "calendars.v1"=>new WorkCalendar{TimeZone=row.Value("TimeZone"),EffectiveFrom=DateOnly.ParseExact(row.Value("EffectiveFrom"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),EffectiveTo=DateOnly.ParseExact(row.Value("EffectiveTo"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture)},
            "calendarDays.v1"=>new CalendarDay{CalendarId=(await Reference<WorkCalendar>(db,scope,row.Value("CalendarCode")))!.Value,Day=DateOnly.ParseExact(row.Value("Day"),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),DayKind=row.Value("DayKind"),Reason=row.Value("Reason")},
            "shifts.v1"=>new WorkShift{CalendarId=(await Reference<WorkCalendar>(db,scope,row.Value("CalendarCode")))!.Value,StartTime=row.Value("StartTime"),EndTime=row.Value("EndTime"),BreakMinutes=int.Parse(row.Value("BreakMinutes"),System.Globalization.CultureInfo.InvariantCulture)},
            _=>null
        };
        if(draft is not null){draft.CompanyId=company;draft.Code=row.Code;draft.Name=row.Name;draft.UpdatedUtc=now;db.Add(draft);return;}
        if(key=="service.v1")db.Add(new ServiceDefinition{CompanyId=company,Code=row.Code,Name=row.Name,Description=row.Value("Description"),UnitCode=row.Value("UnitCode"),StandardHours=row.Value("StandardHours")==""?null:decimal.Parse(row.Value("StandardHours"),System.Globalization.CultureInfo.InvariantCulture),Enabled=false,UpdatedUtc=now});
        else if(key=="customer.v1")db.Add(new Customer{CompanyId=company,Code=row.Code,Name=row.Name,CustomerType=row.Value("CustomerType"),LegalName=row.Value("LegalName"),Phone=row.Value("Phone"),Email=row.Value("Email"),NormalizedName=CustomerModule.NormalizeName(row.Name),NormalizedPhone=CustomerModule.NormalizePhone(row.Value("Phone")),NormalizedEmail=row.Value("Email").ToUpperInvariant(),Active=false,UpdatedUtc=now});
        else throw new InvalidOperationException("Import template has no owner writer");
    }
}
