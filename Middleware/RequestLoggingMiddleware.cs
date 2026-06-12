using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Middleware;

/// <summary>
/// Middleware that logs requests to the /api/loans/* endpoints after the response is committed.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestLoggingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger to record request information.</param>
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Invokes the middleware for the given <see cref="HttpContext"/>.
    /// Logs method, path, status code and elapsed time in milliseconds after the response is completed.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        var path = context.Request.Path.Value ?? string.Empty;

        // Only log requests under /api/loans
        if (!path.StartsWith("/api/loans", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        await _next(context);
        sw.Stop();

        var method = context.Request.Method;
        var statusCode = context.Response.StatusCode;
        var elapsed = sw.Elapsed.TotalMilliseconds;

        if (statusCode >= 200 && statusCode < 300)
        {
            _logger.LogInformation("{Method} {Path} → {StatusCode} in {ElapsedMs}ms", method, path, statusCode, elapsed);
        }
        else if (statusCode >= 400 && statusCode < 500)
        {
            _logger.LogWarning("{Method} {Path} → {StatusCode} in {ElapsedMs}ms", method, path, statusCode, elapsed);
        }
        else if (statusCode >= 500)
        {
            _logger.LogError("{Method} {Path} → {StatusCode} in {ElapsedMs}ms", method, path, statusCode, elapsed);
        }
        else
        {
            _logger.LogInformation("{Method} {Path} → {StatusCode} in {ElapsedMs}ms", method, path, statusCode, elapsed);
        }
    }
}
