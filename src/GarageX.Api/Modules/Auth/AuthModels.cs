// File role: Identity, membership and session data mappings.
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Auth;

public sealed class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string UserName { get; set; } = "";
    public string NormalizedUserName { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsCompanyAdmin { get; set; }
    public bool Disabled { get; set; }
    public bool MustChangePassword { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime? LockedUntilUtc { get; set; }
    public Guid SecurityStamp { get; set; } = Guid.NewGuid();
}
public sealed class LoginSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid SecurityStamp { get; set; }
    public DateTime CreatedUtc { get; set; }
    public DateTime LastSeenUtc { get; set; }
    public DateTime ExpiresUtc { get; set; }
    public bool Revoked { get; set; }
}
public sealed class RefreshCredential
{
    public string TokenHash { get; set; } = "";
    public Guid SessionId { get; set; }
    public DateTime? ConsumedUtc { get; set; }
}
public sealed class SetupState { public int Id { get; set; } = 1; public bool Completed { get; set; } }

public static class AuthModelConfiguration
{
    /// <summary>Map identity, sessions, memberships and related constraints in EF Core.</summary>
    public static void ConfigureAuth(this ModelBuilder model)
    {
        var user = model.Entity<AppUser>();
        user.ToTable("AuthUsers"); user.HasKey(x => x.Id); user.HasAlternateKey(x => new { x.CompanyId, x.Id });
        user.HasIndex(x => new { x.CompanyId, x.NormalizedUserName }).IsUnique();
        user.Property(x => x.UserName).HasMaxLength(80); user.Property(x => x.NormalizedUserName).HasMaxLength(80);
        user.Property(x => x.DisplayName).HasMaxLength(160); user.Property(x => x.PasswordHash).HasMaxLength(512);
        user.HasOne<Company.CompanyRecord>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        var session = model.Entity<LoginSession>(); session.ToTable("AuthSessions"); session.HasKey(x => x.Id);
        session.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        var refresh = model.Entity<RefreshCredential>(); refresh.ToTable("AuthRefreshCredentials"); refresh.HasKey(x => x.TokenHash);
        refresh.Property(x => x.TokenHash).HasMaxLength(64); refresh.HasOne<LoginSession>().WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<SetupState>().ToTable("AuthSetupState").HasData(new SetupState());
    }
}