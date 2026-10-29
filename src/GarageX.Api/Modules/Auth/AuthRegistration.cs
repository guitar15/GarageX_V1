// File role: Authentication, cookies, antiforgery and rate-limit service registration.
using System.Threading.RateLimiting;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Company;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GarageX.Api.Modules.Auth;

public static class AuthRegistration
{
    /// <summary>Register the application authentication, session and request-protection services.</summary>
    public static void AddGarageXAuth(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddOptions<AuthOptions>().Bind(builder.Configuration.GetSection("Auth")).Validate(x => x.IsValid(), "Authentication configuration is missing or invalid.").ValidateOnStart();
        builder.Services.Configure<PasswordHasherOptions>(options => options.IterationCount = 210000);
        builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
        builder.Services.AddSingleton<PasswordTiming>();
        builder.Services.AddScoped<SessionService>(); builder.Services.AddScoped<ScopeService>();
        builder.Services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN"; options.Cookie.Name = "garagex_csrf";
            options.Cookie.HttpOnly = true; options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        });
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<AuthOptions>>((options, auth) =>
        {
            options.MapInboundClaims = false; options.IncludeErrorDetails = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = auth.Value.Issuer, ValidateAudience = true, ValidAudience = auth.Value.Audience,
                ValidateLifetime = true, ValidateIssuerSigningKey = true, RequireSignedTokens = true,
                IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(auth.Value.SigningKey)), ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.Zero,
                NameClaimType = "sub"
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context => { context.Token = context.Request.Cookies[SessionService.AccessCookie]; return Task.CompletedTask; },
                OnTokenValidated = async context =>
                {
                    var user = await context.HttpContext.RequestServices.GetRequiredService<SessionService>().Authenticate(context.Principal!);
                    if (user is null) context.Fail("Session no longer valid.");
                    else context.HttpContext.Items["CurrentUser"] = user;
                },
                OnChallenge = async context => { context.HandleResponse(); await ApiError.Result(401, "SESSION_EXPIRED").ExecuteAsync(context.HttpContext); }
            };
        });
        builder.Services.AddAuthorization();
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.OnRejected = async (context, _) => await ApiError.Result(429, "RATE_LIMITED").ExecuteAsync(context.HttpContext);
            options.AddPolicy("login", http => RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
        });
    }
}