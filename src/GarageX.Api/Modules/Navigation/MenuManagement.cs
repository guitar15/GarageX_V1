// File role: Menu tree, visibility and scoped administration.
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Navigation;

public sealed class MenuEntry
{
    public Guid Id { get; set; }=Guid.NewGuid();public Guid CompanyId { get; set; }
    public string Code { get; set; }="";public string Name { get; set; }="";public string EnglishName { get; set; }="";
    public Guid? ParentId { get; set; }public string Kind { get; set; }="Link";public string RouteKey { get; set; }="";
    public string PermissionCode { get; set; }="";public string Icon { get; set; }="settings";
    public int SortOrder { get; set; }public bool Enabled { get; set; }=true;public bool Deleted { get; set; }public int Version { get; set; }=1;
}
public sealed record MenuInput(string Code,string Name,string EnglishName,Guid? ParentId,string Kind,string RouteKey,string PermissionCode,string Icon,int SortOrder,bool Enabled,int Version);
public static class MenuManagement
{
    public static readonly string[] Routes=["overview","settings","users","branches","company","roles",..Permissions.Resources];
    /// <summary>Check whether a menu destination is available to this caller.</summary>
    public static bool CanOpen(string route,AppUser user,string[] permissions)=>route is "overview" or "settings"|| (route is "users" or "branches" or "company" or "roles" ? user.IsCompanyAdmin : permissions.Contains(route+".read"));
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var e=model.Entity<MenuEntry>();e.ToTable("NavigationMenus");e.HasKey(x=>x.Id);e.HasAlternateKey(x=>new{x.CompanyId,x.Id});e.HasIndex(x=>new{x.CompanyId,x.Code}).IsUnique();
        e.Property(x=>x.Code).HasMaxLength(32);e.Property(x=>x.Name).HasMaxLength(160);e.Property(x=>x.EnglishName).HasMaxLength(160);e.Property(x=>x.Kind).HasMaxLength(16);e.Property(x=>x.RouteKey).HasMaxLength(80);e.Property(x=>x.PermissionCode).HasMaxLength(80);e.Property(x=>x.Icon).HasMaxLength(32);e.Property(x=>x.Version).IsConcurrencyToken();
        e.HasOne<CompanyRecord>().WithMany().HasForeignKey(x=>x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<MenuEntry>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.ParentId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/navigation/menus").RequireAuthorization();
        routes.MapGet("",async(HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var scope=await scopes.Require(http,permission:"menus.read");return Results.Ok(new{items=await db.Set<MenuEntry>().Where(x=>x.CompanyId==scope.User.CompanyId&&!x.Deleted).OrderBy(x=>x.SortOrder).ThenBy(x=>x.Id).ToListAsync(),routes=Routes,permissionCodes=Permissions.Codes});
        });
        routes.MapGet("/effective",async(HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var scope=await scopes.Require(http);var permissions=await Permissions.Effective(db,scope.User,scope.BranchId,scope.Role);
            var entries=await db.Set<MenuEntry>().Where(x=>x.CompanyId==scope.User.CompanyId&&!x.Deleted).OrderBy(x=>x.SortOrder).ThenBy(x=>x.Id).ToListAsync();
            bool AncestorsEnabled(MenuEntry entry){var seen=new HashSet<Guid>();while(true){if(!entry.Enabled||!seen.Add(entry.Id))return false;if(entry.ParentId is null)return true;var parent=entries.Find(x=>x.Id==entry.ParentId);if(parent is null)return false;entry=parent;}}
            var visible=entries.Where(x=>x.Kind=="Link"&&AncestorsEnabled(x)&&permissions.Contains(x.PermissionCode)&&CanOpen(x.RouteKey,scope.User,permissions)).ToList();
            var ids=visible.Select(x=>x.Id).ToHashSet();foreach(var link in visible.ToArray()){var parent=link.ParentId;while(parent is not null){ids.Add(parent.Value);parent=entries.Single(x=>x.Id==parent).ParentId;}}
            return Results.Ok(new{permissions,configured=await db.Set<MenuEntry>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId),items=entries.Where(x=>ids.Contains(x.Id))});
        });
        routes.MapPost("/initialize",async(HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,permission:"menus.write");
            if(await db.Set<MenuEntry>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId))return ApiError.Result(409,"CODE_EXISTS");
            var index=0;foreach(var route in Routes)db.Add(new MenuEntry{CompanyId=scope.User.CompanyId,Code="MENU-"+route.ToUpperInvariant(),Name=route,EnglishName=route,RouteKey=route,PermissionCode=Permissions.Resources.Contains(route)?route+".read":"menus.read",SortOrder=index++});
            sessions.Audit(scope.User,"Navigation.Initialized",scope.User.CompanyId.ToString());await db.SaveChangesAsync();await tx.CommitAsync();return Results.NoContent();
        });
        routes.MapPost("",(MenuInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>Save(null,input,http,db,scopes,sessions));
        routes.MapPut("/{id:guid}",(Guid id,MenuInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>Save(id,input,http,db,scopes,sessions));
        routes.MapDelete("/{id:guid}",async(Guid id,int version,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,permission:"menus.archive");var entry=await db.Set<MenuEntry>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&!x.Deleted);
            if(entry is null)return Results.NotFound();if(entry.Version!=version)return ApiError.Result(409,"VERSION_CONFLICT");
            if(await db.Set<MenuEntry>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.ParentId==id&&!x.Deleted))return ApiError.Result(409,"MASTER_IN_USE");
            entry.Deleted=true;entry.Version++;sessions.Audit(scope.User,"Navigation.Deleted",id.ToString());await db.SaveChangesAsync();await tx.CommitAsync();return Results.NoContent();
        });
    }
    /// <summary>Validate and save an authorized scoped record, including concurrency and audit checks.</summary>
    private static async Task<IResult> Save(Guid? id,MenuInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)
    {
        await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,permission:"menus.write");
        if(!AuthEndpoints.ValidCode(input.Code)||!AuthEndpoints.ValidName(input.Name)||!AuthEndpoints.ValidName(input.EnglishName)||input.SortOrder is <0 or >10000||input.Icon is not("settings" or "car" or "users" or "chart" or "clipboard")
            ||(input.Kind=="Group"?input.RouteKey!=""||input.PermissionCode!="":input.Kind!="Link"||!Routes.Contains(input.RouteKey)||!Permissions.Codes.Contains(input.PermissionCode)))return ApiError.Result(400,"VALIDATION_FAILED");
        var entry=id.HasValue?await db.Set<MenuEntry>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId&&!x.Deleted):new MenuEntry{CompanyId=scope.User.CompanyId,Code=input.Code.ToUpperInvariant()};
        if(entry is null)return Results.NotFound();if(id.HasValue&&entry.Version!=input.Version)return ApiError.Result(409,"VERSION_CONFLICT");if(entry.Code!=input.Code.ToUpperInvariant())return ApiError.Result(409,"MASTER_IDENTITY_LOCKED");
        if(!id.HasValue&&await db.Set<MenuEntry>().CountAsync(x=>x.CompanyId==scope.User.CompanyId)>=500)return ApiError.Result(400,"VALIDATION_FAILED");
        var parent=input.ParentId;var seen=new HashSet<Guid>{entry.Id};while(parent is not null){if(!seen.Add(parent.Value))return ApiError.Result(400,"MENU_CYCLE");var node=await db.Set<MenuEntry>().SingleOrDefaultAsync(x=>x.Id==parent&&x.CompanyId==scope.User.CompanyId&&!x.Deleted&&x.Kind=="Group");if(node is null)return ApiError.Result(400,"VALIDATION_FAILED");parent=node.ParentId;}
        if(input.Kind=="Link"&&await db.Set<MenuEntry>().AnyAsync(x=>x.ParentId==entry.Id&&!x.Deleted))return ApiError.Result(409,"MASTER_IN_USE");
        var before=id.HasValue?JsonSerializer.Serialize(entry):null;entry.Name=input.Name.Trim();entry.EnglishName=input.EnglishName.Trim();entry.ParentId=input.ParentId;entry.Kind=input.Kind;entry.RouteKey=input.RouteKey;entry.PermissionCode=input.PermissionCode;entry.Icon=input.Icon;entry.SortOrder=input.SortOrder;entry.Enabled=input.Enabled;
        if(id.HasValue)entry.Version++;else db.Add(entry);sessions.Audit(scope.User,"Navigation.Saved",entry.Id.ToString(),null,JsonSerializer.Serialize(new{before,after=entry}));await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(entry);
    }
}
