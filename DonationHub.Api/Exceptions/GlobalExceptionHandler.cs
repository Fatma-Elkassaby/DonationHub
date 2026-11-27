using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Exceptions
{
    public sealed class GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception,CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;
            logger.LogError(exception,"An unhandled exception occurred. TraceId: {TraceId}",traceId);
            var problemDetails = new ProblemDetails
            {
                Type = "https://httpstatuses.io/500",
                Title = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError
            };
            problemDetails.Extensions["code"] = "General.InternalServerError";
            problemDetails.Extensions["traceId"] = traceId;
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(problemDetails,cancellationToken);
            return true;
        }
    }
}
