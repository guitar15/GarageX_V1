// File role: Chart-of-account draft schema and scoped CRUD.
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Accounting;
public sealed class Account : DraftRecord { public string AccountType { get; set; } = ""; }
public sealed record AccountInput(string Code, string Name, int Version, string AccountType) : IDraftInput;
public static class AccountingModule
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model) { model.ConfigureDraft<Account>("AccountingAccounts", true); model.Entity<Account>().Property(x => x.AccountType).HasMaxLength(16); }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app) => app.MapDraftEndpoints<Account, AccountInput>("/api/accounting/accounts", true,
        input => input.AccountType is "Asset" or "Liability" or "Equity" or "Revenue" or "Expense",
        (entity, input) => entity.AccountType = input.AccountType,
        canArchive: async (db,scope,entity) => !await db.Set<AccountMapping>().AnyAsync(x=>x.CompanyId==scope.User.CompanyId&&!x.Archived&&(x.DebitAccountId==entity.Id||x.CreditAccountId==entity.Id)));
}
