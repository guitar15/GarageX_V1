// File role: Customer directory validation and scoped lifecycle integration checks.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GarageX.Api.Modules.Crm;
using GarageX.Api.Modules.Company;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class CustomerTests
{
    private const string Path = "/api/crm/customers";
    private static CustomerInput Input(string code = "C001") => new(code, "Individual", "คนทดสอบ", "", "02-000-0000", "customer@example.invalid", true, 0);

    [DatabaseFact]
    public async Task Customer_identity_duplicates_versions_and_inactive_history_are_preserved()
    {
        await using var app = await SecurityApp.Create();
        var created = await app.Send(app.Admin, Path, Input()); Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("possibleDuplicate").GetBoolean());
        var id = json.RootElement.GetProperty("customer").GetProperty("id").GetGuid();
        var duplicate = await app.Send(app.Admin, Path, Input("C002") with { Name = " คนทดสอบ ", Phone = "(02) 000 0000", Email = "CUSTOMER@example.invalid" });
        using var candidate = JsonDocument.Parse(await duplicate.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Created, duplicate.StatusCode); Assert.True(candidate.RootElement.GetProperty("possibleDuplicate").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, (await app.Send(app.Admin, Path, Input("c001"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin, Path + "/" + id, Input("NEW") with { Version = 1 }, HttpMethod.Put)).StatusCode);
        var requests = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => app.Send(app.Admin, Path + "/" + id, Input() with { Version = 1, Active = false }, HttpMethod.Put)));
        Assert.Single(requests, r => r.StatusCode == HttpStatusCode.OK); Assert.Single(requests, r => r.StatusCode == HttpStatusCode.Conflict);
        using var inactive = JsonDocument.Parse(await app.Admin.GetStringAsync(Path + "?inactive=true&search=020000000"));
        Assert.Equal(1, inactive.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(id, inactive.RootElement.GetProperty("items")[0].GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.OK, (await app.Send(app.Admin, Path + "/" + id, Input() with { Version = 2 }, HttpMethod.Put)).StatusCode);
        await using var db = app.Context();
        Assert.Equal(2, await db.Set<Customer>().CountAsync());
        var audits = await db.Set<AuditEntry>().Where(x => x.Action.StartsWith("Customer.")).ToListAsync();
        var auditText = JsonSerializer.Serialize(audits);
        Assert.DoesNotContain("customer@example.invalid", auditText); Assert.DoesNotContain("02-000-0000", auditText);
        Assert.Equal(4, audits.Count);
    }

    [DatabaseFact]
    public async Task Customers_are_company_scoped_and_only_company_admin_can_write()
    {
        await using var app = await SecurityApp.Create();
        Guid foreignId;
        await using (var db = app.Context())
        {
            var other = new CompanyRecord { Code = "OTHER", Name = "Other company" }; db.Add(other);
            var foreign = new Customer { CompanyId = other.Id, Code = "C001", CustomerType = "Individual", Name = "Secret", NormalizedName = "SECRET", NormalizedEmail = "CUSTOMER@EXAMPLE.INVALID" }; db.Add(foreign);
            await db.SaveChangesAsync(); foreignId = foreign.Id;
        }
        var result = await app.Send(app.Admin, Path, Input());
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        using var created = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
        Assert.False(created.RootElement.GetProperty("possibleDuplicate").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, (await app.Send(app.Admin, Path + "/" + foreignId, Input() with { Version = 1 }, HttpMethod.Put)).StatusCode);
        foreach (var role in new[] { "Viewer", "Editor" })
        {
            var (_, client) = await app.AddUser(role.ToLowerInvariant(), role);
            using (client)
            {
                using var list = JsonDocument.Parse(await client.GetStringAsync(Path));
                Assert.Equal(1, list.RootElement.GetProperty("total").GetInt32());
                Assert.Equal(HttpStatusCode.Forbidden, (await app.Send(client, Path, Input("C003"))).StatusCode);
                client.DefaultRequestHeaders.Remove("X-Branch-Id"); client.DefaultRequestHeaders.Add("X-Branch-Id", Guid.NewGuid().ToString());
                Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Path)).StatusCode);
            }
        }
        using var anonymous = app.Client(); Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(Path)).StatusCode);
    }

    [DatabaseFact]
    public async Task Customers_validate_contacts_and_paginate_without_losing_records()
    {
        await using var app = await SecurityApp.Create();
        foreach (var input in new[] { Input() with { CustomerType = "Insurer" }, Input() with { CustomerType = "Organization", LegalName = "" }, Input() with { Phone = "abc123" }, Input() with { Email = "invalid" }, Input() with { Name = " " } })
            Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin, Path, input)).StatusCode);
        await using (var db = app.Context())
        {
            db.AddRange(Enumerable.Range(0, 25).Select(i => new Customer { CompanyId = app.CompanyId, Code = $"PAGE{i:D3}", CustomerType = "Individual", Name = $"ลูกค้า {i}", NormalizedName = $"ลูกค้า {i}" })); await db.SaveChangesAsync();
        }
        using var first = JsonDocument.Parse(await app.Admin.GetStringAsync(Path + "?page=1&pageSize=20"));
        using var second = JsonDocument.Parse(await app.Admin.GetStringAsync(Path + "?page=2&pageSize=20"));
        Assert.Equal(25, first.RootElement.GetProperty("total").GetInt32()); Assert.Equal(20, first.RootElement.GetProperty("items").GetArrayLength()); Assert.Equal(5, second.RootElement.GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Admin.GetAsync(Path + "?pageSize=101")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Admin.GetAsync(Path + "?search=" + new string('a', 81))).StatusCode);
    }
}
