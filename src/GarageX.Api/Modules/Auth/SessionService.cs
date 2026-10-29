// File role: Session validation, token rotation, cookies and audit creation.
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GarageX.Api.Modules.Auth;

public sealed class SessionService(AppDbContext db, IOptions<AuthOptions> settings, TimeProvider clock, IWebHostEnvironment environment)
{
    public const string AccessCookie = "garagex_access";
    public const string RefreshCookie = "garagex_refresh";
    private readonly AuthOptions options = settings.Value;
    public DateTime Now => clock.GetUtcNow().UtcDateTime;
    /// <summary>Hash a token or value before storing/comparing it.</summary>
    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
    /// <summary>Check whether this input or session satisfies its current validity rules.</summary>
    public bool Valid(LoginSession session, AppUser user) => !session.Revoked && !user.Disabled && session.SecurityStamp == user.SecurityStamp && session.ExpiresUtc > Now && session.LastSeenUtc.AddMinutes(options.IdleMinutes) > Now;
    /// <summary>Resolve the signed-in user from the presented claims and live session.</summary>
    public async Task<AppUser?> Authenticate(ClaimsPrincipal principal)
    {
        if (!Guid.TryParse(principal.FindFirstValue("sub"), out var userId) || !Guid.TryParse(principal.FindFirstValue("sid"), out var sessionId)) return null;
        var session = await db.Set<LoginSession>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == sessionId && x.UserId == userId);
        var user = await db.Set<AppUser>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == userId);
        return session is not null && user is not null && Valid(session, user) ? user : null;
    }
    /// <summary>Create a new server-side login session for the user.</summary>
    public LoginSession Create(AppUser user)
    {
        var session = new LoginSession { UserId = user.Id, SecurityStamp = user.SecurityStamp, CreatedUtc = Now, LastSeenUtc = Now, ExpiresUtc = Now.AddHours(options.AbsoluteHours) };
        db.Add(session); return session;
    }
    /// <summary>Rotate the refresh token for an existing session.</summary>
    public string NewRefresh(LoginSession session)
    {
        var token = session.Id.ToString("N") + "." + Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
        db.Add(new RefreshCredential { TokenHash = Hash(token), SessionId = session.Id }); return token;
    }
    /// <summary>Write protected authentication cookies for the current session.</summary>
    public void SetCookies(HttpContext http, AppUser user, LoginSession session, string refresh)
    {
        var expires = Now.AddMinutes(options.AccessMinutes);
        if (expires > session.ExpiresUtc) expires = session.ExpiresUtc;
        var jwt = new JwtSecurityToken(options.Issuer, options.Audience,
            [new Claim("sub", user.Id.ToString()), new Claim("sid", session.Id.ToString())],
            notBefore: Now, expires: expires, signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(options.SigningKey)), SecurityAlgorithms.HmacSha256));
        http.Response.Cookies.Append(AccessCookie, new JwtSecurityTokenHandler().WriteToken(jwt), Cookie("/", expires));
        http.Response.Cookies.Append(RefreshCookie, refresh, Cookie("/api/auth", session.ExpiresUtc));
    }
    /// <summary>Expire authentication cookies at logout.</summary>
    public void ClearCookies(HttpContext http)
    {
        http.Response.Cookies.Delete(AccessCookie, Cookie("/", Now));
        http.Response.Cookies.Delete(RefreshCookie, Cookie("/api/auth", Now));
    }
    /// <summary>Create a cookie with the required security and lifetime settings.</summary>
    private CookieOptions Cookie(string path, DateTime expires) => new() { HttpOnly = true, Secure = !environment.IsDevelopment(), SameSite = SameSiteMode.Strict, Path = path, Expires = new DateTimeOffset(expires, TimeSpan.Zero), IsEssential = true };
    /// <summary>Stage an actor-attributed audit entry in the current database unit of work.</summary>
    public void Audit(AppUser user, string action, string entityId, Guid? branchId = null, string changes = "") => db.Add(new AuditEntry { CompanyId = user.CompanyId, BranchId = branchId, ActorId = user.Id, Action = action, EntityId = entityId, Changes = changes, OccurredUtc = Now });
}