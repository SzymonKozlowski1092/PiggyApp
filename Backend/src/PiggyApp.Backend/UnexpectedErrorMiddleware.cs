using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace PiggyApp.Backend;

internal sealed class UnexpectedErrorMiddleware(ILogger<UnexpectedErrorMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected exception occurred.");
            if (context.Response.HasStarted)
                throw;

            var factory = context.RequestServices.GetRequiredService<ProblemDetailsFactory>();
            var problemDetails = factory.CreateProblemDetails(
                context,
                statusCode: StatusCodes.Status500InternalServerError,
                title: "InternalServerError",
                detail: "An unexpected error occurred. Please try again later.");

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
