// File role: Stable API error shape used when validation, scope or concurrency checks fail.
namespace GarageX.Api.Infrastructure;

public sealed class ApiError(int status, string code) : Exception(code)
{
    public int Status { get; } = status;
    public string Code { get; } = code;
    /// <summary>Build the response for the current draft and related details.</summary>
    public static IResult Result(int status, string code) => Results.Problem(statusCode: status, title: code, extensions: new Dictionary<string, object?> { ["code"] = code });
}