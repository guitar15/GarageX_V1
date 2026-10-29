using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Infrastructure;

public static class AutomaticCode
{
    // Caller holds the company lock and transaction; include archived rows to prevent reuse.
    public static async Task<string> Create(IQueryable<string> codes, string prefix)
    {
        var next = await codes.LongCountAsync() + 1;
        string code;
        do { code = prefix + "-" + (next++).ToString("D6", CultureInfo.InvariantCulture); }
        while (await codes.AnyAsync(x => x == code));
        return code;
    }
}
