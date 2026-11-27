using System.Diagnostics;

namespace StudentManagement.Middleware
{
    /// <summary>
    /// Logs the method, path, status code and duration of every HTTP request.
    /// Registered first in the pipeline so it also sees responses produced by
    /// the exception-handling middleware.
    /// </summary>
    public class RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await next(context);
            }
            finally
            {
                stopwatch.Stop();

                var status = context.Response.StatusCode;
                var level = status >= 500 ? LogLevel.Error
                          : status >= 400 ? LogLevel.Warning
                          : LogLevel.Information;

                logger.Log(
                    level,
                    "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMilliseconds} ms",
                    context.Request.Method,
                    context.Request.Path,
                    status,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
