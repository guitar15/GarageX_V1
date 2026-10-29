// File role: Ensures unimplemented live financial and stock mutations fail closed.
using System.Net;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class FinancialMutationGateTests
{
    [DatabaseFact]
    public async Task Unimplemented_financial_and_stock_transactions_cannot_be_started()
    {
        await using var app = await SecurityApp.Create();
        int before;
        await using (var db = app.Context()) before = await db.Set<AuditEntry>().CountAsync();

        var paths = new[]
        {
            "/api/billing/invoices", "/api/billing/payments", "/api/billing/allocations",
            "/api/billing/refunds", "/api/tax/documents", "/api/accounting/journals",
            "/api/inventory/issues", "/api/pos/sales"
        };
        foreach (var path in paths)
        {
            using var response = await app.Send(app.Admin, path, new { source = "synthetic-gate-test" });
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        await using (var db = app.Context()) Assert.Equal(before, await db.Set<AuditEntry>().CountAsync());
        using var readiness = await app.Admin.GetAsync("/api/billing/readiness");
        Assert.Equal(HttpStatusCode.OK, readiness.StatusCode);
        Assert.Contains("INVOICE_ISSUANCE_NOT_IMPLEMENTED", await readiness.Content.ReadAsStringAsync());
    }
}
