using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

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
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "HttpRequestException occurred.");

                if (context.Response.HasStarted) throw;

                await Handle(
                    context,
                    StatusCodes.Status502BadGateway,
                    "BadGateway",
                    "An error occurred while processing the request. Please try again later.");
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "JsonException occurred.");

                if (context.Response.HasStarted) throw;
                await Handle(
                    context,
                    StatusCodes.Status502BadGateway,
                    "BadGateway",
                    "Invalid JSON format in the request body.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected exception occurred.");

                if (context.Response.HasStarted) throw;

                await Handle(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "InternalServerError",
                    "An unexpected error occurred. Please try again later.");
            }
        }

        private static async Task Handle(
            HttpContext context,
            int statusCode,
            string title,
            string detail)
        {
            var factory = context.RequestServices
                .GetRequiredService<ProblemDetailsFactory>();

            var problemDetails = factory.CreateProblemDetails(
                context,
                statusCode: statusCode,
                title: title,
                detail: detail
            );

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
