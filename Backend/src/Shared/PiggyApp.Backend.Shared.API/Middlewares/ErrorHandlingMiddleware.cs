using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PiggyApp.Backend.Shared.API.Middlewares
{
    public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected exception occurred.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                var factory = context.RequestServices.GetRequiredService<ProblemDetailsFactory>();

                var problemDetails = factory.CreateProblemDetails(
                    context,
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "InternalServerError",
                    detail: "An unexpected error occurred. Please try again later."
                );

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/problem+json";

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }
    }
}
