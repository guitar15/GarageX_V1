// File role: Sanitizes unexpected server errors before sending a problem response.
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GarageX.Api.Infrastructure;

public sealed class SafeExceptionHandler(IProblemDetailsService problems, ILogger<SafeExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>Log an unexpected exception safely and return a sanitized error response.</summary>
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError("Unhandled {ExceptionType}; trace {TraceId}", exception.GetType().Name, context.TraceIdentifier);
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var problem = new ProblemDetails
        {
            Status = 500, Title = "An unexpected error occurred.",
            Extensions = { ["code"] = "UNEXPECTED_ERROR", ["traceId"] = context.TraceIdentifier }
        };
        if (!await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem }))
        {
            // An unsupported Accept header must not rethrow the original exception into diagnostic logs.
            await context.Response.WriteAsJsonAsync(problem, cancellationToken);
        }
        return true;
    }
}