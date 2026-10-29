// File role: Master-data directory, archive and permission integration checks.
using System.Net;
using System.Text.Json;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageX.IntegrationTests;

public sealed class DirectoryTests
{
    private static async Task<AppUser[]> SeedDirectory(SecurityApp app)
    {
        await using var db = app.Context();
        var hash = await db.Set<AppUser>().Where(x => x.Id == app.AdminId).Select(x => x.PasswordHash).SingleAsync();
        var users = Enumerable.Range(0, 205).Select(i => new AppUser { CompanyId = app.CompanyId, UserName = $"person{i:D3}", NormalizedUserName = $"PERSON{i:D3}", DisplayName = $"ผู้ใช้ {i:D3}", PasswordHash = hash }).ToArray();
        db.AddRange(users);
        db.AddRange(users.Select(x => new BranchMembership { CompanyId = app.CompanyId, BranchId = app.BranchId, UserId = x.Id, Role = "Viewer" }));
        var foreign = new CompanyRecord { Code = "OUTSIDE", Name = "Outside company" };
        db.Add(foreign);
        db.Add(new AppUser { CompanyId = foreign.Id, UserName = "person_foreign", NormalizedUserName = "PERSON_FOREIGN", DisplayName = "ผู้ใช้ Outside", PasswordHash = hash, IsCompanyAdmin = true });
        await db.SaveChangesAsync();
        return users;
    }

    [DatabaseFact]
    public async Task Users_beyond_200_are_searchable_and_paged_without_cross_company_data()
    {
        await using var app = await SecurityApp.Create();
        await SeedDirectory(app);
        var ids = new HashSet<Guid>();
        for (var page = 1; page <= 3; page++)
        {
            using var result = JsonDocument.Parse(await app.Admin.GetStringAsync($"/api/company/users?page={page}&pageSize=100&search=person"));
            Assert.Equal(205, result.RootElement.GetProperty("total").GetInt32());
            var items = result.RootElement.GetProperty("items");
            Assert.Equal(page == 3 ? 5 : 100, items.GetArrayLength());
            foreach (var item in items.EnumerateArray()) { Assert.True(ids.Add(item.GetProperty("id").GetGuid())); Assert.False(item.TryGetProperty("passwordHash", out _)); }
        }
        Assert.Equal(205, ids.Count);
        using var search = JsonDocument.Parse(await app.Admin.GetStringAsync("/api/company/users?search=" + Uri.EscapeDataString("ผู้ใช้ 204")));
        Assert.Equal("person204", search.RootElement.GetProperty("items")[0].GetProperty("userName").GetString());
        using var empty = JsonDocument.Parse(await app.Admin.GetStringAsync("/api/company/users?page=100000&search=no-match"));
        Assert.Equal(0, empty.RootElement.GetProperty("items").GetArrayLength());
        foreach (var query in new[] { "page=0", "page=100001", "pageSize=0", "pageSize=101", "search=" + new string('x',81) })
            Assert.Equal(HttpStatusCode.BadRequest, (await app.Admin.GetAsync("/api/company/users?" + query)).StatusCode);
        var (_, viewer) = await app.AddUser("reader"); using (viewer)
            Assert.Equal(HttpStatusCode.Forbidden, (await viewer.GetAsync("/api/company/users?search=person204")).StatusCode);
    }

    [DatabaseFact]
    public async Task Approver_search_keeps_selection_outside_page_but_rechecks_eligibility()
    {
        await using var app = await SecurityApp.Create();
        var users = await SeedDirectory(app);
        using var last = JsonDocument.Parse(await app.Admin.GetStringAsync("/api/company/approvers?search=person&page=3&pageSize=100"));
        Assert.Equal(205, last.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(5, last.RootElement.GetProperty("items").GetArrayLength());
        using var selected = JsonDocument.Parse(await app.Admin.GetStringAsync($"/api/company/approvers?search=no-match&selectedId={users[204].Id}"));
        Assert.Equal(0, selected.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(users[204].Id, selected.RootElement.GetProperty("selected").GetProperty("id").GetGuid());
        Guid foreign;
        await using (var db = app.Context())
        {
            await db.Set<AppUser>().Where(x => x.Id == users[204].Id).ExecuteUpdateAsync(update => update.SetProperty(x => x.Disabled, true));
            await db.Set<AppUser>().Where(x => x.Id == users[203].Id).ExecuteUpdateAsync(update => update.SetProperty(x => x.MustChangePassword, true));
            await db.Set<BranchMembership>().Where(x => x.UserId == users[202].Id).ExecuteDeleteAsync();
            foreign = await db.Set<AppUser>().Where(x => x.UserName == "person_foreign").Select(x => x.Id).SingleAsync();
        }
        foreach (var id in new[] { users[204].Id, users[203].Id, users[202].Id, foreign, Guid.NewGuid() })
        {
            using var result = JsonDocument.Parse(await app.Admin.GetStringAsync($"/api/company/approvers?search=person&selectedId={id}"));
            Assert.Equal(202, result.RootElement.GetProperty("total").GetInt32());
            Assert.Equal(JsonValueKind.Null, result.RootElement.GetProperty("selected").ValueKind);
        }
        Assert.Equal(HttpStatusCode.BadRequest, (await app.Send(app.Admin,"/api/approvals/routes",new { code="DENIED",name="Ineligible",version=0,operation="Tax",approverId=users[204].Id })).StatusCode);
        foreach (var query in new[] { "page=-1", "pageSize=101", "selectedId=invalid", "search="+new string('x',81) })
            Assert.Equal(HttpStatusCode.BadRequest, (await app.Admin.GetAsync("/api/company/approvers?"+query)).StatusCode);
    }
}
