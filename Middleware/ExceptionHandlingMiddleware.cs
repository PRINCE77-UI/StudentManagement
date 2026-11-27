using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Middleware
{
    /// <summary>
    /// Catches any unhandled exception and returns a consistent JSON error
    /// (RFC 7807 ProblemDetails) instead of leaking a stack trace.
    /// </summary>
    public class ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Unexpected server error",
                    Detail = "Something went wrong while processing the request."
                });
            }
        }
    }
}
