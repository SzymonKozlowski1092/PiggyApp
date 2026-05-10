using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;
using PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors;
using System.Net;

namespace PiggyApp.Identity.API.Extensions
{
    public static class ControllerBaseExtensions
    {
        public static ActionResult<T> ToProblem<T>(this ControllerBase controller, ICommandError error)
        {
            return new ObjectResult(CreateProblemDetails(controller, error))
            {
                StatusCode = error.Status
            };
        }

        public static IActionResult ToProblem(this ControllerBase controller, ICommandError error)
        {
            return new ObjectResult(CreateProblemDetails(controller, error))
            {
                StatusCode = error.Status
            };
        }

        private static ProblemDetails CreateProblemDetails(ControllerBase controller, ICommandError error)
        {
            var factory = controller.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();

            if (error is ValidationError validationError)
            {
                var validationProblem = new ValidationProblemDetails(
                    validationError
                    .Errors
                    .ToDictionary(x => x.Key, x => x.Value))
                {
                    Status = validationError.Status,
                    Title = GetTitle(validationError.Status),
                    Detail = validationError.Message,
                    Instance = controller.HttpContext.Request.Path,
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1"
                };
                
                validationProblem.Extensions["httpMethod"] = controller.HttpContext.Request.Method;
                validationProblem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;

                return validationProblem;
            }

            return factory.CreateProblemDetails(
                controller.HttpContext,
                statusCode: error.Status,
                title: GetTitle(error.Status),
                detail: error.Message,
                instance: controller.HttpContext.Request.Path
            );
        }

        private static string GetTitle(int statusCode)
        {
            return Enum.IsDefined(typeof(HttpStatusCode), statusCode)
                ? ((HttpStatusCode)statusCode).ToString()
                : "Error";
        }
    }
}