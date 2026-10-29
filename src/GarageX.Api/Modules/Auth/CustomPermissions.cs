// File role: Role grants and effective-permission calculation for company and branch users.
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Auth;

public sealed class CustomRole
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool Active { get; set; } = true;
    public int Version { get; set; } = 1;
}
public sealed class RolePermission { public Guid RoleId { get; set; } public string Permission { get; set; } = ""; }
public sealed class UserCustomRole { public Guid CompanyId { get; set; } public Guid UserId { get; set; } public Guid BranchId { get; set; } public Guid RoleId { get; set; } }
public sealed record RoleInput(string Code, string Name, bool Active, int Version, string[] Permissions);
public sealed record RoleAssignmentInput(Guid UserId, Guid BranchId, Guid[] RoleIds, Guid UserVersion);

public static class Permissions
{
    // Fixed operation codes are owned by application routes, not editable permission definitions.
    public static readonly string[] Resources = ["stockCounts","vehicles","workorders","vehicleTypes","energyTypes","accounts","taxes","discounts","credits","approvals","customers","services",
        "contacts","brands","vehicleModels","units","items","conversions","warehouses","bins","suppliers","supplierTerms",
        "employees","departments","positions","skills","shifts","calendars","calendarDays","leaveTypes","otRules","compensationRules",
        "paymentChannels","billing","tiers","periods","accountMappings","content","promotions","menus"];
    public static readonly string[] Codes = Resources.SelectMany(x => x is "customers" or "services" or "vehicles" or "workorders" or "stockCounts" ? new[] {x+".read",x+".write"} : new[] { x+".read",x+".write",x+".archive" }).Append("workorders.receive").Append("workorders.recordCustomerEvidence").Concat(new[]{"workorders.execute","workorders.approveExecution","workorders.assign","workorders.qc","workorders.deliver","workorders.close","workorders.trialStock"}).ToArray();
    private static readonly string[] Restricted = ["employees","departments","positions","skills","shifts","calendars","calendarDays","leaveTypes","otRules","compensationRules","menus"];
    /// <summary>Combine role grants into the permissions effective for this branch.</summary>
    public static async Task<string[]> Effective(AppDbContext db, AppUser user, Guid branchId, string role)
    {
        if (user.IsCompanyAdmin) return Codes;
        var allowed = Resources.Where(x => !Restricted.Contains(x)).Select(x => x + ".read").ToHashSet();
        if (role == "Editor") foreach(var resource in new[] {"taxes","discounts","credits","approvals"}) { allowed.Add(resource+".write"); allowed.Add(resource+".archive"); }
        var grants = await (from assignment in db.Set<UserCustomRole>() join custom in db.Set<CustomRole>() on assignment.RoleId equals custom.Id
            join grant in db.Set<RolePermission>() on custom.Id equals grant.RoleId
            where assignment.CompanyId == user.CompanyId && assignment.UserId == user.Id && assignment.BranchId == branchId && custom.CompanyId == user.CompanyId && custom.Active
            select grant.Permission).ToListAsync();
        allowed.UnionWith(grants.Where(Codes.Contains)); return allowed.Order().ToArray();
    }
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var role = model.Entity<CustomRole>(); role.ToTable("AuthCustomRoles"); role.HasKey(x=>x.Id); role.HasAlternateKey(x=>new{x.CompanyId,x.Id});
        role.HasIndex(x=>new{x.CompanyId,x.Code}).IsUnique(); role.Property(x=>x.Code).HasMaxLength(32); role.Property(x=>x.Name).HasMaxLength(160); role.Property(x=>x.Version).IsConcurrencyToken();
        role.HasOne<CompanyRecord>().WithMany().HasForeignKey(x=>x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        var grant=model.Entity<RolePermission>(); grant.ToTable("AuthRolePermissions"); grant.HasKey(x=>new{x.RoleId,x.Permission}); grant.Property(x=>x.Permission).HasMaxLength(80);
        grant.HasOne<CustomRole>().WithMany().HasForeignKey(x=>x.RoleId).OnDelete(DeleteBehavior.Cascade);
        var assignment=model.Entity<UserCustomRole>(); assignment.ToTable("AuthUserCustomRoles"); assignment.HasKey(x=>new{x.UserId,x.BranchId,x.RoleId});
        assignment.HasOne<CustomRole>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.RoleId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        assignment.HasOne<AppUser>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.UserId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
        assignment.HasOne<BranchRecord>().WithMany().HasForeignKey(x=>new{x.CompanyId,x.BranchId}).HasPrincipalKey(x=>new{x.CompanyId,x.Id}).OnDelete(DeleteBehavior.Restrict);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/auth/roles").RequireAuthorization();
        routes.MapGet("",async(HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var scope=await scopes.Require(http,companyAdmin:true);
            var roles=await db.Set<CustomRole>().Where(x=>x.CompanyId==scope.User.CompanyId).OrderBy(x=>x.Code).ToListAsync();
            var grants=await db.Set<RolePermission>().Where(x=>db.Set<CustomRole>().Any(r=>r.Id==x.RoleId && r.CompanyId==scope.User.CompanyId)).ToListAsync();
            return Results.Ok(new{items=roles.Select(r=>new{r.Id,r.Code,r.Name,r.Active,r.Version,permissions=grants.Where(g=>g.RoleId==r.Id).Select(g=>g.Permission)}),permissionCodes=Codes});
        });
        routes.MapPost("",(RoleInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>Save(null,input,http,db,scopes,sessions));
        routes.MapPut("/{id:guid}",(Guid id,RoleInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>Save(id,input,http,db,scopes,sessions));
        routes.MapGet("/assignments/{userId:guid}",async(Guid userId,HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var scope=await scopes.Require(http,companyAdmin:true);
            if(!await db.Set<AppUser>().AnyAsync(x=>x.Id==userId&&x.CompanyId==scope.User.CompanyId))return Results.NotFound();
            return Results.Ok(await db.Set<UserCustomRole>().Where(x=>x.CompanyId==scope.User.CompanyId&&x.UserId==userId).ToListAsync());
        });
        routes.MapPost("/assignments",async(RoleAssignmentInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,companyAdmin:true);
            if(input.RoleIds is null||input.RoleIds.Length>100||input.RoleIds.Distinct().Count()!=input.RoleIds.Length)return ApiError.Result(400,"VALIDATION_FAILED");
            var user=await db.Set<AppUser>().SingleOrDefaultAsync(x=>x.Id==input.UserId&&x.CompanyId==scope.User.CompanyId&&!x.Disabled);
            if(user is null||!await db.Set<BranchRecord>().AnyAsync(x=>x.Id==input.BranchId&&x.CompanyId==scope.User.CompanyId&&x.Active)
                ||(!user.IsCompanyAdmin&&!await db.Set<BranchMembership>().AnyAsync(x=>x.UserId==user.Id&&x.BranchId==input.BranchId&&x.CompanyId==scope.User.CompanyId))
                ||await db.Set<CustomRole>().CountAsync(x=>input.RoleIds.Contains(x.Id)&&x.CompanyId==scope.User.CompanyId&&x.Active)!=input.RoleIds.Length)return ApiError.Result(400,"VALIDATION_FAILED");
            if(user.SecurityStamp!=input.UserVersion)return ApiError.Result(409,"VERSION_CONFLICT"); user.SecurityStamp=Guid.NewGuid();
            await db.Set<UserCustomRole>().Where(x=>x.UserId==input.UserId&&x.BranchId==input.BranchId).ExecuteDeleteAsync();
            foreach(var roleId in input.RoleIds)db.Add(new UserCustomRole{CompanyId=scope.User.CompanyId,UserId=user.Id,BranchId=input.BranchId,RoleId=roleId});
            await db.Set<LoginSession>().Where(x=>x.UserId==user.Id).ExecuteUpdateAsync(u=>u.SetProperty(x=>x.Revoked,true));
            sessions.Audit(scope.User,"Auth.CustomRolesAssigned",user.Id.ToString(),input.BranchId,JsonSerializer.Serialize(input.RoleIds));
            await db.SaveChangesAsync();await tx.CommitAsync();return Results.NoContent();
        });
    }
    /// <summary>Validate and save an authorized scoped record, including concurrency and audit checks.</summary>
    private static async Task<IResult> Save(Guid? id,RoleInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)
    {
        await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,companyAdmin:true);
        if(!AuthEndpoints.ValidCode(input.Code)||!AuthEndpoints.ValidName(input.Name)||input.Permissions is null||input.Permissions.Length>Codes.Length||input.Permissions.Distinct().Count()!=input.Permissions.Length||input.Permissions.Any(p=>!Codes.Contains(p)))return ApiError.Result(400,"VALIDATION_FAILED");
        if(input.Permissions.Any(p=>!p.EndsWith(".read")&&!input.Permissions.Contains(p[..p.LastIndexOf('.')]+".read")))return ApiError.Result(400,"VALIDATION_FAILED");
        var role=id.HasValue?await db.Set<CustomRole>().SingleOrDefaultAsync(x=>x.Id==id&&x.CompanyId==scope.User.CompanyId):new CustomRole{CompanyId=scope.User.CompanyId,Code=input.Code.ToUpperInvariant()};
        if(role is null)return Results.NotFound();if(!id.HasValue&&await db.Set<CustomRole>().CountAsync(x=>x.CompanyId==scope.User.CompanyId)>=100)return ApiError.Result(400,"VALIDATION_FAILED");if(id.HasValue&&role.Version!=input.Version)return ApiError.Result(409,"VERSION_CONFLICT");
        if(role.Code!=input.Code.ToUpperInvariant())return ApiError.Result(409,"MASTER_IDENTITY_LOCKED");
        role.Name=input.Name.Trim();role.Active=input.Active;if(id.HasValue)role.Version++;else db.Add(role);
        await db.Set<RolePermission>().Where(x=>x.RoleId==role.Id).ExecuteDeleteAsync();foreach(var code in input.Permissions)db.Add(new RolePermission{RoleId=role.Id,Permission=code});
        var affected=db.Set<UserCustomRole>().Where(x=>x.RoleId==role.Id).Select(x=>x.UserId);
        await db.Set<LoginSession>().Where(x=>affected.Contains(x.UserId)).ExecuteUpdateAsync(x=>x.SetProperty(s=>s.Revoked,true));
        sessions.Audit(scope.User,"Auth.CustomRoleSaved",role.Id.ToString(),null,JsonSerializer.Serialize(new{role.Code,role.Active,role.Version,input.Permissions}));
        await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(role);
    }
}

