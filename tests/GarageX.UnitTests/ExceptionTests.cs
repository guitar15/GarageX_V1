// File role: Unit checks for safe server exception handling.
using GarageX.Api.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace GarageX.UnitTests;

public sealed class ExceptionTests
{
    [Theory]
    [InlineData("application/json")]
    [InlineData("text/html")]
    public async Task Exception_response_contains_code_and_trace_but_no_secret(string accept)
    {
        var services = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
        using var body = new MemoryStream();
        var http = new DefaultHttpContext { RequestServices = services, TraceIdentifier = "test-trace" };
        http.Response.Body = body;
        http.Request.Headers.Accept = accept;
        var handler = new SafeExceptionHandler(services.GetRequiredService<IProblemDetailsService>(), NullLogger<SafeExceptionHandler>.Instance);
        Assert.True(await handler.TryHandleAsync(http, new InvalidOperationException("password=secret-value"), default));
        body.Position = 0;
        var json = await new StreamReader(body).ReadToEndAsync();
        Assert.Equal(500, http.Response.StatusCode);
        Assert.Contains("UNEXPECTED_ERROR", json);
        Assert.Contains("test-trace", json);
        Assert.DoesNotContain("secret-value", json);
    }
}