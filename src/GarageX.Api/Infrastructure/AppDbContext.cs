// File role: EF Core database model and design-time context creation for the modular monolith.
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GarageX.Api.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Compose each module's EF model into one database without moving ownership into the host.</summary>
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.ConfigureCompany(); model.ConfigureAuth(); AuditEntry.Configure(model);
        CompanyProfile.Configure(model);
        Modules.Crm.Vehicles.Configure(model);
        Modules.WorkOrders.Intake.Configure(model);
        Modules.Crm.CrmMasterData.Configure(model);
        Modules.Inventory.InventoryMasterData.Configure(model);
        Modules.Purchasing.PurchasingMasterData.Configure(model);
        Modules.Hr.HrMasterData.Configure(model);
        Modules.Hr.Employees.Configure(model);
        Modules.Billing.BillingMasterData.Configure(model);
        Modules.Loyalty.LoyaltyMasterData.Configure(model);
        Modules.Accounting.AccountingMasterData.Configure(model);
        Modules.Cms.CmsMasterData.Configure(model);
        Permissions.Configure(model);
        Modules.Navigation.MenuManagement.Configure(model);
        Modules.Crm.CustomerModule.Configure(model);
        Modules.Service.ServiceCatalog.Configure(model);
        Modules.Accounting.AccountingModule.Configure(model); Modules.Tax.TaxModule.Configure(model);
        Modules.Pricing.PricingModule.Configure(model); Modules.Billing.BillingModule.Configure(model); Modules.Approvals.ApprovalsModule.Configure(model);
    }
}
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    /// <summary>Create a context for EF tooling from an environment-supplied connection string.</summary>
    public AppDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__GarageX") ?? "Server=127.0.0.1;Database=garagex_dev;User=not_configured";
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseMySql(connection, new MariaDbServerVersion(new Version(11, 4, 13))).Options);
    }
}
