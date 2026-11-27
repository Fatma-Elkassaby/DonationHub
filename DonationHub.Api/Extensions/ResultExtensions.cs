using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;
using DonationHub.Domain.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Extensions
{
    public static class ResultExtensions
    {
        private static int GetStatusCode(ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.PayloadTooLarge => StatusCodes.Status413PayloadTooLarge,
                ErrorType.UnprocessableEntity => StatusCodes.Status422UnprocessableEntity,
                ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        private static ProblemDetails CreateProblemDetails(Error error,HttpContext httpContext)
        {
            var statusCode = GetStatusCode(error.Type);
            var problemDetails = new ProblemDetails
            {
                Type = $"https://httpstatuses.io/{statusCode}",
                Title = error.Message,
                Status = statusCode
            };
            problemDetails.Extensions["code"] = error.Code;
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            if (error is ValidationError validationError)
            {
                problemDetails.Extensions["errors"] = validationError.Errors;
            }
            return problemDetails;
        }

        public static IActionResult ToActionResult<T>(this Result<T> result,HttpContext httpContext)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value);
            var problemDetails = CreateProblemDetails(result.Error, httpContext);
            return new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status,
                ContentTypes = { "application/problem+json" }
            };
        }

        public static IActionResult ToActionResult(this Result result,HttpContext httpContext)
        {
            if (result.IsSuccess)
                return new NoContentResult();
            var problemDetails = CreateProblemDetails(result.Error, httpContext);
            return new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status,
                ContentTypes = { "application/problem+json" }
            };
        }
    }
}
