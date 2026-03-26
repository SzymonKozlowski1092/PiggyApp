using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace PiggyApp.API.Middlewares
{
    public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next.Invoke(context);
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, ex.Message);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                var statusCode = StatusCodes.Status500InternalServerError;
                var problemDetailsFactory = context.RequestServices.GetRequiredService<ProblemDetailsFactory>();

                var problemDetails = problemDetailsFactory.CreateProblemDetails(
                    context,
                    statusCode: statusCode,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred. Please try again later.",
                    instance: context.Request.Path
                );

                problemDetails.Extensions["httpMethod"] = context.Request.Method;

                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/problem+json";

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }
    }
}
