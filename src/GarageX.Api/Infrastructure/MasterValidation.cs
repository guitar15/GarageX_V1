// File role: Shared checks for contact values, safe URLs and shift times.
using System.Net.Mail;
using System.Globalization;
using System.Text.RegularExpressions;
namespace GarageX.Api.Infrastructure;
public static class MasterValidation
{
    /// <summary>Validate a phone value using the shared master-data rule.</summary>
    public static bool Phone(string? value) => value is not null && (value.Length==0 || (Regex.IsMatch(value,@"^\+?[0-9 ()-]{7,32}$")&&value.Count(char.IsAsciiDigit)>=7));
    /// <summary>Validate an optional email address without silently rewriting it.</summary>
    public static bool Email(string? value) => value is not null && (value.Length==0 || (MailAddress.TryCreate(value,out var email)&&email.Address==value));
    /// <summary>Allow only empty or absolute HTTPS URLs without embedded credentials.</summary>
    public static bool SafeUrl(string? value) => value is not null && (value.Length==0 || (Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme=="https"&&string.IsNullOrEmpty(uri.UserInfo)));
    /// <summary>Validate a shift interval and its break duration.</summary>
    public static bool Shift(string? start,string? end,int breaks)
    {
        if(!TimeOnly.TryParseExact(start,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var from)||!TimeOnly.TryParseExact(end,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var to)||from==to)return false;
        var minutes=(to.ToTimeSpan()-from.ToTimeSpan()).TotalMinutes;if(minutes<0)minutes+=1440;return breaks>=0&&breaks<minutes;
    }
}
