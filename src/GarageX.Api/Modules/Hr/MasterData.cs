// File role: HR reference catalogs including departments, positions, calendars and shifts.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Hr;

public sealed class Department : DraftRecord
{
}
public sealed record DepartmentInput(string Code, string Name, int Version) : IDraftInput;

public sealed class JobPosition : DraftRecord
{
    public Guid DepartmentId { get; set; }
}
public sealed record JobPositionInput(string Code, string Name, int Version, Guid DepartmentId) : IDraftInput;

public sealed class WorkSkill : DraftRecord
{
    public string Description { get; set; } = "";
}
public sealed record WorkSkillInput(string Code, string Name, int Version, string Description) : IDraftInput;

public sealed class WorkCalendar : DraftRecord
{
    public string TimeZone { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record WorkCalendarInput(string Code, string Name, int Version, string TimeZone, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public sealed class CalendarDay : DraftRecord
{
    public Guid CalendarId { get; set; }
    public DateOnly Day { get; set; }
    public string DayKind { get; set; } = "";
    public string Reason { get; set; } = "";
}
public sealed record CalendarDayInput(string Code, string Name, int Version, Guid CalendarId, DateOnly Day, string DayKind, string Reason) : IDraftInput;

public sealed class WorkShift : DraftRecord
{
    public Guid CalendarId { get; set; }
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public int BreakMinutes { get; set; }
}
public sealed record WorkShiftInput(string Code, string Name, int Version, Guid CalendarId, string StartTime, string EndTime, int BreakMinutes) : IDraftInput;

public sealed class LeaveType : DraftRecord
{
    public string Unit { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Entitlement { get; set; }
    public string PayTreatment { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record LeaveTypeInput(string Code, string Name, int Version, string Unit, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Entitlement, string PayTreatment, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public sealed class OvertimeRule : DraftRecord
{
    public string Basis { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Multiplier { get; set; }
    public int RoundingMinutes { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record OvertimeRuleInput(string Code, string Name, int Version, string Basis, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Multiplier, int RoundingMinutes, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public sealed class CompensationRule : DraftRecord
{
    public string Kind { get; set; } = "";
    public string Calculation { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)] public decimal Rate { get; set; }
    public string Currency { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly EffectiveTo { get; set; }
}
public sealed record CompensationRuleInput(string Code, string Name, int Version, string Kind, string Calculation, [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Rate, string Currency, DateOnly EffectiveFrom, DateOnly EffectiveTo) : IDraftInput;

public static class HrMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<Department>("HrDepartmentDrafts", true);
        model.ConfigureDraft<JobPosition>("HrJobPositionDrafts", true);
        model.Entity<GarageX.Api.Modules.Hr.Department>().HasAlternateKey("CompanyId","Id");
        model.Entity<JobPosition>().HasOne<GarageX.Api.Modules.Hr.Department>().WithMany().HasForeignKey("CompanyId","DepartmentId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.ConfigureDraft<WorkSkill>("HrWorkSkillDrafts", true);
        model.Entity<WorkSkill>().Property(x=>x.Description).HasMaxLength(500);
        model.ConfigureDraft<WorkCalendar>("HrWorkCalendarDrafts", true);
        model.Entity<WorkCalendar>().Property(x=>x.TimeZone).HasMaxLength(32);
        model.ConfigureDraft<CalendarDay>("HrCalendarDayDrafts", true);
        model.Entity<GarageX.Api.Modules.Hr.WorkCalendar>().HasAlternateKey("CompanyId","Id");
        model.Entity<CalendarDay>().HasOne<GarageX.Api.Modules.Hr.WorkCalendar>().WithMany().HasForeignKey("CompanyId","CalendarId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<CalendarDay>().Property(x=>x.DayKind).HasMaxLength(32);
        model.Entity<CalendarDay>().Property(x=>x.Reason).HasMaxLength(500);
        model.Entity<CalendarDay>().HasIndex("CompanyId","CalendarId","Day").IsUnique();
        model.ConfigureDraft<WorkShift>("HrWorkShiftDrafts", true);
        model.Entity<GarageX.Api.Modules.Hr.WorkCalendar>().HasAlternateKey("CompanyId","Id");
        model.Entity<WorkShift>().HasOne<GarageX.Api.Modules.Hr.WorkCalendar>().WithMany().HasForeignKey("CompanyId","CalendarId").HasPrincipalKey("CompanyId","Id").OnDelete(DeleteBehavior.Restrict);
        model.Entity<WorkShift>().Property(x=>x.StartTime).HasMaxLength(5);
        model.Entity<WorkShift>().Property(x=>x.EndTime).HasMaxLength(5);
        model.ConfigureDraft<LeaveType>("HrLeaveTypeDrafts", true);
        model.Entity<LeaveType>().Property(x=>x.Unit).HasMaxLength(32);
        model.Entity<LeaveType>().Property(x=>x.Entitlement).HasPrecision(18,4);
        model.Entity<LeaveType>().Property(x=>x.PayTreatment).HasMaxLength(32);
        model.ConfigureDraft<OvertimeRule>("HrOvertimeRuleDrafts", true);
        model.Entity<OvertimeRule>().Property(x=>x.Basis).HasMaxLength(32);
        model.Entity<OvertimeRule>().Property(x=>x.Multiplier).HasPrecision(18,4);
        model.ConfigureDraft<CompensationRule>("HrCompensationRuleDrafts", true);
        model.Entity<CompensationRule>().Property(x=>x.Kind).HasMaxLength(32);
        model.Entity<CompensationRule>().Property(x=>x.Calculation).HasMaxLength(32);
        model.Entity<CompensationRule>().Property(x=>x.Rate).HasPrecision(18,4);
        model.Entity<CompensationRule>().Property(x=>x.Currency).HasMaxLength(32);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<Department,DepartmentInput>("/api/hr/masters/departments",true,
            i=> true,
            (e,i)=>{},
            validateReferences:null,
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<GarageX.Api.Modules.Hr.JobPosition>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.DepartmentId==e.Id && !x.Archived) && !await db.Set<Employee>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.DepartmentId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"departments");
        app.MapDraftEndpoints<JobPosition,JobPositionInput>("/api/hr/masters/positions",true,
            i=> (i.DepartmentId != Guid.Empty),
            (e,i)=>{e.DepartmentId=i.DepartmentId;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Hr.Department>().AnyAsync(x=>x.Id==i.DepartmentId && x.CompanyId==scope.User.CompanyId && !x.Archived),
            validateChange:null,
            canArchive:async(db,scope,e)=>!await db.Set<Employee>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.PositionId==e.Id&&!x.Archived), immutableCode:true,redactAudit:false,permission:"positions",
            validateReferencesChange:async(db,scope,e,i)=>e.DepartmentId==i.DepartmentId||!await db.Set<Employee>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.PositionId==e.Id&&!x.Archived));
        app.MapDraftEndpoints<WorkSkill,WorkSkillInput>("/api/hr/masters/skills",true,
            i=> (i.Description is not null && i.Description.Length <= 500),
            (e,i)=>{e.Description=i.Description.Trim();},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"skills");
        app.MapDraftEndpoints<WorkCalendar,WorkCalendarInput>("/api/hr/masters/calendars",true,
            i=> (i.TimeZone is "Asia/Bangkok") && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.TimeZone=i.TimeZone.Trim();e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:(e,i)=>e.EffectiveFrom==i.EffectiveFrom&&e.EffectiveTo==i.EffectiveTo,
            canArchive:async(db,scope,e)=>!await db.Set<GarageX.Api.Modules.Hr.CalendarDay>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.CalendarId==e.Id && !x.Archived) && !await db.Set<GarageX.Api.Modules.Hr.WorkShift>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId && x.CalendarId==e.Id && !x.Archived), immutableCode:true,redactAudit:false,permission:"calendars");
        app.MapDraftEndpoints<CalendarDay,CalendarDayInput>("/api/hr/masters/calendarDays",true,
            i=> (i.CalendarId != Guid.Empty) && (i.Day.Year >= 2000 && i.Day.Year <= 2200) && (i.DayKind is "Working" or "Holiday") && (i.Reason is not null && i.Reason.Length <= 500 && !string.IsNullOrWhiteSpace(i.Reason)),
            (e,i)=>{e.CalendarId=i.CalendarId;e.Day=i.Day;e.DayKind=i.DayKind.Trim();e.Reason=i.Reason.Trim();},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Hr.WorkCalendar>().AnyAsync(x=>x.Id==i.CalendarId && x.CompanyId==scope.User.CompanyId && !x.Archived) && await db.Set<WorkCalendar>().AnyAsync(x=>x.Id==i.CalendarId&&x.CompanyId==scope.User.CompanyId&&!x.Archived&&i.Day>=x.EffectiveFrom&&i.Day<x.EffectiveTo),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"calendarDays");
        app.MapDraftEndpoints<WorkShift,WorkShiftInput>("/api/hr/masters/shifts",true,
            i=> (i.CalendarId != Guid.Empty) && (i.StartTime is not null && i.StartTime.Length <= 5 && !string.IsNullOrWhiteSpace(i.StartTime)) && (i.EndTime is not null && i.EndTime.Length <= 5 && !string.IsNullOrWhiteSpace(i.EndTime)) && (i.BreakMinutes >= 0 && i.BreakMinutes <= 1439) && (MasterValidation.Shift(i.StartTime,i.EndTime,i.BreakMinutes)),
            (e,i)=>{e.CalendarId=i.CalendarId;e.StartTime=i.StartTime.Trim();e.EndTime=i.EndTime.Trim();e.BreakMinutes=i.BreakMinutes;},
            validateReferences:async(db,scope,i)=>await db.Set<GarageX.Api.Modules.Hr.WorkCalendar>().AnyAsync(x=>x.Id==i.CalendarId && x.CompanyId==scope.User.CompanyId && !x.Archived),
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"shifts");
        app.MapDraftEndpoints<LeaveType,LeaveTypeInput>("/api/hr/masters/leaveTypes",true,
            i=> (i.Unit is "Day" or "Hour") && (i.Entitlement >= 0 && i.Entitlement <= 9999m && decimal.Round(i.Entitlement,4)==i.Entitlement) && (i.PayTreatment is "Paid" or "Unpaid" or "Pending") && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.Unit=i.Unit.Trim();e.Entitlement=i.Entitlement;e.PayTreatment=i.PayTreatment.Trim();e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"leaveTypes");
        app.MapDraftEndpoints<OvertimeRule,OvertimeRuleInput>("/api/hr/masters/otRules",true,
            i=> (i.Basis is "HourlyRate") && (i.Multiplier >= 0 && i.Multiplier <= 100m && decimal.Round(i.Multiplier,4)==i.Multiplier) && (i.RoundingMinutes >= 0 && i.RoundingMinutes <= 60) && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.Multiplier > 0 && i.EffectiveTo > i.EffectiveFrom),
            (e,i)=>{e.Basis=i.Basis.Trim();e.Multiplier=i.Multiplier;e.RoundingMinutes=i.RoundingMinutes;e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"otRules");
        app.MapDraftEndpoints<CompensationRule,CompensationRuleInput>("/api/hr/masters/compensationRules",true,
            i=> (i.Kind is "Earning" or "Deduction") && (i.Calculation is "FixedAmount" or "PerHour" or "Percent") && (i.Rate >= 0 && i.Rate <= 99999999999999.9999m && decimal.Round(i.Rate,4)==i.Rate) && (i.Currency is "THB" or "USD" or "EUR") && (i.EffectiveFrom.Year >= 2000 && i.EffectiveFrom.Year <= 2200) && (i.EffectiveTo.Year >= 2000 && i.EffectiveTo.Year <= 2200) && (i.EffectiveTo > i.EffectiveFrom && (i.Calculation != "Percent" || i.Rate <= 100)),
            (e,i)=>{e.Kind=i.Kind.Trim();e.Calculation=i.Calculation.Trim();e.Rate=i.Rate;e.Currency=i.Currency.Trim();e.EffectiveFrom=i.EffectiveFrom;e.EffectiveTo=i.EffectiveTo;},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"compensationRules");
    }
}
