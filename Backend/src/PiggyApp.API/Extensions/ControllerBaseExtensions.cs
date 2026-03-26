using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using PiggyApp.Application.Common.Results;
using System.Net;

namespace PiggyApp.API.Extensions
{
    public static class ControllerBaseExtensions
    {
        public static ActionResult<T> TCommandResultErrorToResponse<T>(this ControllerBase controller, CommandResult<T> result)
        {
            var statusCode = MapCommandErrorToHttpStatusCode(result.ErrorType ?? ErrorType.Unknown);
            var problemDetails = CreateProblemDetails(controller, statusCode, result.ErrorMessage!);

            return new ObjectResult(problemDetails) { StatusCode = statusCode };
        }

        public static IActionResult CommandResultErrorToResponse(this ControllerBase controller, CommandResult result)
        {
            var statusCode = MapCommandErrorToHttpStatusCode(result.ErrorType ?? ErrorType.Unknown);
            var problemDetails = CreateProblemDetails(controller, statusCode, result.ErrorMessage!);

            return new ObjectResult(problemDetails) { StatusCode = statusCode };
        }

        private static ProblemDetails CreateProblemDetails(ControllerBase controller, int httpCode, string errorMeessage)
        {
            var problemDetailsFactory = controller.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
            var problemDetails = problemDetailsFactory
                .CreateProblemDetails(
                controller.HttpContext,
                statusCode: httpCode,
                title: ((HttpStatusCode)httpCode).ToString(),
                detail: errorMeessage,
                instance: controller.HttpContext.Request.Path
                );
            problemDetails.Extensions["httpMethod"] = controller.HttpContext.Request.Method;

            return problemDetails;
        }

        private static int MapCommandErrorToHttpStatusCode(ErrorType commandError)
        {
            return commandError switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.InvalidCredentials => StatusCodes.Status401Unauthorized,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.BadRequest => StatusCodes.Status400BadRequest,
                ErrorType.Gone => StatusCodes.Status410Gone,
                ErrorType.Unknown => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status500InternalServerError
            };
        }
    }
}
