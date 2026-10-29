// File role: Configuration limits for authentication and session settings.
namespace GarageX.Api.Modules.Auth;

public sealed class AuthOptions
{
    public string SigningKey { get; set; } = "";
    public string SetupTokenHash { get; set; } = "";
    public string Issuer { get; set; } = "GarageX";
    public string Audience { get; set; } = "GarageX.Web";
    public int MinimumPasswordLength { get; set; }
    public int MaxFailedAttempts { get; set; }
    public int LockoutMinutes { get; set; }
    public int IdleMinutes { get; set; }
    public int AbsoluteHours { get; set; }
    public int AccessMinutes { get; set; }
    /// <summary>Check whether configured authentication values meet required bounds.</summary>
    public bool IsValid()
    {
        try { return Convert.FromBase64String(SigningKey).Length >= 32 && MinimumPasswordLength >= 12 && MinimumPasswordLength <= 128 && MaxFailedAttempts > 0 && LockoutMinutes > 0 && IdleMinutes > 0 && AbsoluteHours > 0 && AccessMinutes > 0 && AccessMinutes <= IdleMinutes; }
        catch (FormatException) { return false; }
    }
}