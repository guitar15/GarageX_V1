// File role: Company profile draft fields and scoped API.
using System.Text.Json;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Company;
public sealed record CompanyProfileInput(string Name,string Phone,string Email,string Address,string OpeningHours,string LogoUrl,int Version);
public sealed record BranchUpdateInput(string Name,bool Active,int Version);
public static class CompanyProfile
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        var e=model.Entity<CompanyRecord>();e.Property(x=>x.Phone).HasMaxLength(32);e.Property(x=>x.Email).HasMaxLength(254);e.Property(x=>x.Address).HasMaxLength(500);e.Property(x=>x.OpeningHours).HasMaxLength(500);e.Property(x=>x.LogoUrl).HasMaxLength(500);e.Property(x=>x.Version).IsConcurrencyToken();model.Entity<BranchRecord>().Property(x=>x.Version).IsConcurrencyToken();
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        var routes=app.MapGroup("/api/company").RequireAuthorization();
        routes.MapGet("/branches/{id:guid}",async(Guid id,HttpContext http,AppDbContext db,ScopeService scopes)=>{
            var scope=await scopes.Require(http,companyAdmin:true);
            var branch=await db.Set<BranchRecord>().AsNoTracking().Where(x=>x.CompanyId==scope.User.CompanyId&&x.Id==id).Select(x=>new{x.Id,x.Code,x.Name,x.Active}).SingleOrDefaultAsync();
            return branch is null?Results.NotFound():Results.Ok(branch);
        });
        routes.MapGet("/profile",async(HttpContext http,AppDbContext db,ScopeService scopes)=>{var scope=await scopes.Require(http,companyAdmin:true);return Results.Ok(await db.Set<CompanyRecord>().SingleAsync(x=>x.Id==scope.User.CompanyId));});
        routes.MapPut("/profile",async(CompanyProfileInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,companyAdmin:true);
            if(!AuthEndpoints.ValidName(input.Name)||!MasterValidation.Phone(input.Phone)||!MasterValidation.Email(input.Email)||input.Email.Length>254||input.Address is null||input.Address.Length>500||input.OpeningHours is null||input.OpeningHours.Length>500||input.LogoUrl is null||input.LogoUrl.Length>500||!MasterValidation.SafeUrl(input.LogoUrl))return ApiError.Result(400,"VALIDATION_FAILED");
            var company=await db.Set<CompanyRecord>().SingleAsync(x=>x.Id==scope.User.CompanyId);if(company.Version!=input.Version)return ApiError.Result(409,"VERSION_CONFLICT");
            company.Name=input.Name.Trim();company.Phone=input.Phone.Trim();company.Email=input.Email.Trim();company.Address=input.Address.Trim();company.OpeningHours=input.OpeningHours.Trim();company.LogoUrl=input.LogoUrl.Trim();company.Version++;
            sessions.Audit(scope.User,"Company.ProfileUpdated",company.Id.ToString(),null,JsonSerializer.Serialize(new{company.Id,company.Version}));await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(company);
        });
        routes.MapGet("/branches",async(HttpContext http,AppDbContext db,ScopeService scopes)=>{var scope=await scopes.Require(http,companyAdmin:true);return Results.Ok(await db.Set<BranchRecord>().Where(x=>x.CompanyId==scope.User.CompanyId).OrderBy(x=>x.Code).ToListAsync());});
        routes.MapPut("/branches/{id:guid}",async(Guid id,BranchUpdateInput input,HttpContext http,AppDbContext db,ScopeService scopes,SessionService sessions)=>{
            await using var tx=await db.Database.BeginTransactionAsync();await scopes.LockCompany(http);var scope=await scopes.Require(http,companyAdmin:true);
            var branch=await db.Set<BranchRecord>().SingleOrDefaultAsync(x=>x.CompanyId==scope.User.CompanyId&&x.Id==id);if(branch is null)return Results.NotFound();if(branch.Version!=input.Version)return ApiError.Result(409,"VERSION_CONFLICT");if(!AuthEndpoints.ValidName(input.Name))return ApiError.Result(400,"VALIDATION_FAILED");
            if(branch.Active&&!input.Active){
                if(await Modules.WorkOrders.Intake.HasBranchWork(db,scope.User.CompanyId,id)||await db.Set<Modules.Hr.Employee>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&x.PrimaryBranchId==id&&!x.Archived))return ApiError.Result(409,"MASTER_IN_USE");
                if(await db.Set<BranchRecord>().CountAsync(x=>x.CompanyId==scope.User.CompanyId&&x.Active)<=1)return ApiError.Result(409,"LAST_BRANCH_REQUIRED");
                if(await db.Set<BranchMembership>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Inventory.Warehouse>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Tax.TaxPolicy>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Pricing.DiscountPolicy>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Billing.CreditPolicy>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Approvals.ApprovalRoute>().AnyAsync(x=>x.BranchId==id)||await db.Set<Modules.Cms.PromotionDraft>().AnyAsync(x=>x.BranchId==id))return ApiError.Result(409,"MASTER_IN_USE");
            }
            branch.Name=input.Name.Trim();branch.Active=input.Active;branch.Version++;sessions.Audit(scope.User,"Company.BranchUpdated",id.ToString(),id,JsonSerializer.Serialize(new{branch.Active,branch.Version}));await db.SaveChangesAsync();await tx.CommitAsync();return Results.Ok(branch);
        });
    }
}
