// File role: Login, refresh, logout and identity endpoints with password and session protections.
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GarageX.Api.Modules.Auth;

public sealed class PasswordTiming(IPasswordHasher<AppUser> hasher)
{
    public string DummyHash { get; } = hasher.HashPassword(new AppUser(), Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
}
public sealed record LoginInput(string CompanyCode, string UserName, string Password);
public sealed record SetupInput(string SetupCode, string CompanyCode, string CompanyName, string BranchCode, string BranchName, string UserName, string DisplayName, string Password);
public sealed record ChangePasswordInput(string CurrentPassword, string NewPassword);

public static class AuthEndpoints
{
    /// <summary>Validate a short stable business code before storage or lookup.</summary>
    public static bool ValidCode(string? code) => code is not null && Regex.IsMatch(code, "^[A-Za-z0-9][A-Za-z0-9_-]{0,31}$");
    /// <summary>Validate the allowed username characters and length.</summary>
    public static bool ValidUserName(string? userName) => userName is not null && Regex.IsMatch(userName, "^[A-Za-z0-9._-]{3,80}$");
    /// <summary>Reject blank or overlong display names.</summary>
    public static bool ValidName(string? name) => !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 160;
    /// <summary>Check password length and nonblank content against configured policy.</summary>
    public static bool ValidPassword(string? password, AuthOptions options) => password is not null && password.Length >= options.MinimumPasswordLength && password.Length <= 128 && !string.IsNullOrWhiteSpace(password);
    /// <summary>Load and lock the user row before a concurrent identity mutation.</summary>
    public static async Task<AppUser?> LockUser(AppDbContext db, Guid id) => (await db.Set<AppUser>().FromSqlInterpolated($"SELECT * FROM AuthUsers WHERE Id = {id} FOR UPDATE").ToListAsync()).SingleOrDefault();

    /// <summary>Register authentication endpoints and their security checks.</summary>
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var routes = app.MapGroup("/api/auth");
        routes.MapGet("/csrf", (HttpContext http, IAntiforgery antiforgery) =>
        {
            http.Response.Headers.CacheControl = "no-store";
            return Results.Ok(new { token = antiforgery.GetAndStoreTokens(http).RequestToken });
        }).AllowAnonymous();
        routes.MapGet("/setup-status", async (AppDbContext db, IWebHostEnvironment environment, IOptions<AuthOptions> options) =>
            Results.Ok(new { required = environment.IsDevelopment() && options.Value.SetupTokenHash.Length == 64 && !await db.Set<SetupState>().AnyAsync(x => x.Completed) })).AllowAnonymous();
        routes.MapPost("/setup", async (SetupInput input, HttpContext http, AppDbContext db, IWebHostEnvironment environment, IOptions<AuthOptions> settings, IPasswordHasher<AppUser> hasher, SessionService sessions) =>
        {
            var options = settings.Value;
            if (!environment.IsDevelopment() || http.Connection.RemoteIpAddress is not { } address || !System.Net.IPAddress.IsLoopback(address) || options.SetupTokenHash.Length != 64 || input.SetupCode is null || input.SetupCode.Length > 200 || !CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(SessionService.Hash(input.SetupCode)), System.Text.Encoding.ASCII.GetBytes(options.SetupTokenHash)))
                return ApiError.Result(403, "SETUP_NOT_AUTHORIZED");
            if (!ValidCode(input.CompanyCode) || !ValidCode(input.BranchCode) || !ValidName(input.CompanyName) || !ValidName(input.BranchName) || !ValidUserName(input.UserName) || !ValidName(input.DisplayName) || !ValidPassword(input.Password, options))
                return ApiError.Result(400, "VALIDATION_FAILED");
            await using var transaction = await db.Database.BeginTransactionAsync();
            var state = (await db.Set<SetupState>().FromSqlRaw("SELECT * FROM AuthSetupState WHERE Id = 1 FOR UPDATE").ToListAsync()).Single();
            if (state.Completed) return ApiError.Result(409, "SETUP_ALREADY_COMPLETED");
            var company = new CompanyRecord { Code = input.CompanyCode.ToUpperInvariant(), Name = input.CompanyName.Trim() };
            var branch = new BranchRecord { CompanyId = company.Id, Code = input.BranchCode.ToUpperInvariant(), Name = input.BranchName.Trim() };
            var user = new AppUser { CompanyId = company.Id, UserName = input.UserName, NormalizedUserName = input.UserName.ToUpperInvariant(), DisplayName = input.DisplayName.Trim(), IsCompanyAdmin = true };
            user.PasswordHash = hasher.HashPassword(user, input.Password);
            db.AddRange(company, branch, user); state.Completed = true;
            sessions.Audit(user, "Setup.Completed", user.Id.ToString(), branch.Id);
            await db.SaveChangesAsync(); await transaction.CommitAsync();
            return Results.Ok(new { code = "SETUP_COMPLETED" });
        }).AllowAnonymous().RequireRateLimiting("login");
        routes.MapPost("/login", async (LoginInput input, HttpContext http, AppDbContext db, IOptions<AuthOptions> settings, IPasswordHasher<AppUser> hasher, PasswordTiming timing, SessionService sessions) =>
        {
            var options = settings.Value;
            if (input.Password is null || input.Password.Length > 128 || !ValidCode(input.CompanyCode) || !ValidUserName(input.UserName)) return ApiError.Result(401, "LOGIN_FAILED");
            var code = input.CompanyCode.ToUpperInvariant(); var name = input.UserName.ToUpperInvariant();
            var companyId = await db.Set<CompanyRecord>().Where(x => x.Code == code).Select(x => (Guid?)x.Id).SingleOrDefaultAsync();
            var userId = await db.Set<AppUser>().Where(x => x.CompanyId == companyId && x.NormalizedUserName == name).Select(x => (Guid?)x.Id).SingleOrDefaultAsync();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var user = userId.HasValue ? await LockUser(db, userId.Value) : null;
            var verification = hasher.VerifyHashedPassword(user ?? new AppUser(), user?.PasswordHash ?? timing.DummyHash, input.Password);
            if (user is null) return ApiError.Result(401, "LOGIN_FAILED");
            if (user.Disabled || user.LockedUntilUtc > sessions.Now) return ApiError.Result(401, "LOGIN_FAILED");
            if (verification == PasswordVerificationResult.Failed)
            {
                user.FailedAttempts++;
                if (user.FailedAttempts >= options.MaxFailedAttempts) { user.LockedUntilUtc = sessions.Now.AddMinutes(options.LockoutMinutes); user.FailedAttempts = 0; }
                sessions.Audit(user, "Auth.LoginFailed", user.Id.ToString());
                await db.SaveChangesAsync(); await transaction.CommitAsync();
                return ApiError.Result(401, "LOGIN_FAILED");
            }
            user.FailedAttempts = 0; user.LockedUntilUtc = null;
            if (verification == PasswordVerificationResult.SuccessRehashNeeded) user.PasswordHash = hasher.HashPassword(user, input.Password);
            var session = sessions.Create(user); var refresh = sessions.NewRefresh(session);
            sessions.Audit(user, "Auth.Login", session.Id.ToString());
            await db.SaveChangesAsync(); await transaction.CommitAsync();
            sessions.SetCookies(http, user, session, refresh);
            return Results.Ok(new { mustChangePassword = user.MustChangePassword });
        }).AllowAnonymous().RequireRateLimiting("login");
        routes.MapPost("/refresh", async (HttpContext http, AppDbContext db, SessionService sessions) =>
        {
            var token = http.Request.Cookies[SessionService.RefreshCookie];
            if (token is null || token.Length > 200 || !Guid.TryParseExact(token.Split('.')[0], "N", out var id)) return ApiError.Result(401, "SESSION_EXPIRED");
            await using var transaction = await db.Database.BeginTransactionAsync();
            var session = (await db.Set<LoginSession>().FromSqlInterpolated($"SELECT * FROM AuthSessions WHERE Id = {id} FOR UPDATE").ToListAsync()).SingleOrDefault();
            var credential = await db.Set<RefreshCredential>().FindAsync(SessionService.Hash(token));
            if (session is null || credential is null || credential.SessionId != id) return ApiError.Result(401, "SESSION_EXPIRED");
            var user = await db.Set<AppUser>().SingleAsync(x => x.Id == session.UserId);
            if (!sessions.Valid(session, user) || credential.ConsumedUtc.HasValue)
            {
                session.Revoked = true; sessions.Audit(user, "Auth.RefreshRejected", id.ToString());
                await db.SaveChangesAsync(); await transaction.CommitAsync(); sessions.ClearCookies(http);
                return ApiError.Result(401, "SESSION_EXPIRED");
            }
            credential.ConsumedUtc = sessions.Now;
            var refresh = sessions.NewRefresh(session);
            await db.SaveChangesAsync(); await transaction.CommitAsync();
            sessions.SetCookies(http, user, session, refresh);
            return Results.NoContent();
        }).AllowAnonymous().RequireRateLimiting("login");
        routes.MapGet("/me", async (HttpContext http, AppDbContext db) =>
        {
            var user = (AppUser)http.Items["CurrentUser"]!;
            var company = await db.Set<CompanyRecord>().SingleAsync(x => x.Id == user.CompanyId);
            var branches = db.Set<BranchRecord>().Where(x => x.CompanyId == user.CompanyId && x.Active);
            if (!user.IsCompanyAdmin) branches = branches.Where(x => db.Set<BranchMembership>().Any(m => m.UserId == user.Id && m.CompanyId == user.CompanyId && m.BranchId == x.Id));
            var branchData = await branches.OrderBy(x => x.Code).Select(x => new { x.Id, x.Code, x.Name, role = user.IsCompanyAdmin ? "Admin" : db.Set<BranchMembership>().Where(m => m.UserId == user.Id && m.BranchId == x.Id).Select(m => m.Role).First() }).ToListAsync();
            http.Response.Headers.CacheControl = "no-store";
            return Results.Ok(new { user.Id, user.UserName, user.DisplayName, user.IsCompanyAdmin, user.MustChangePassword, company = new { company.Id, company.Code, company.Name }, branches = branchData });
        }).RequireAuthorization();
        routes.MapPost("/logout", async (HttpContext http, AppDbContext db, SessionService sessions) =>
        {
            var id = Guid.Parse(http.User.FindFirstValue("sid")!);
            var session = await db.Set<LoginSession>().SingleAsync(x => x.Id == id);
            session.Revoked = true;
            sessions.Audit((AppUser)http.Items["CurrentUser"]!, "Auth.Logout", id.ToString());
            await db.SaveChangesAsync(); sessions.ClearCookies(http); return Results.NoContent();
        }).RequireAuthorization();
        routes.MapPost("/change-password", async (ChangePasswordInput input, HttpContext http, AppDbContext db, IPasswordHasher<AppUser> hasher, IOptions<AuthOptions> settings, SessionService sessions) =>
        {
            if (!ValidPassword(input.NewPassword, settings.Value) || input.CurrentPassword is null || input.CurrentPassword.Length > 128 || input.NewPassword == input.CurrentPassword) return ApiError.Result(400, "PASSWORD_INVALID");
            var id = Guid.Parse(http.User.FindFirstValue("sub")!);
            await using var transaction = await db.Database.BeginTransactionAsync();
            var user = (await LockUser(db, id))!;
            if (hasher.VerifyHashedPassword(user, user.PasswordHash, input.CurrentPassword) == PasswordVerificationResult.Failed) return ApiError.Result(400, "PASSWORD_INVALID");
            user.PasswordHash = hasher.HashPassword(user, input.NewPassword); user.SecurityStamp = Guid.NewGuid(); user.MustChangePassword = false;
            await db.Set<LoginSession>().Where(x => x.UserId == id).ExecuteUpdateAsync(update => update.SetProperty(x => x.Revoked, true));
            sessions.Audit(user, "Auth.PasswordChanged", id.ToString());
            await db.SaveChangesAsync(); await transaction.CommitAsync(); sessions.ClearCookies(http);
            return Results.Ok(new { code = "SIGN_IN_AGAIN" });
        }).RequireAuthorization().RequireRateLimiting("login");
    }
}