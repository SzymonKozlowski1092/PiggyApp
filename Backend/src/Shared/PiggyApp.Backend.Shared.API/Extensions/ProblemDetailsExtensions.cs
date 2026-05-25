using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace PiggyApp.Backend.Shared.API.Extensions;

public static class ProblemDetailsExtensions
{
    public static IServiceCollection AddSharedProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                EnrichProblemDetails(
                    context.HttpContext,
                    context.ProblemDetails);
            };
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var factory = context.HttpContext.RequestServices
                    .GetRequiredService<ProblemDetailsFactory>();

                var validationProblemDetails = factory.CreateValidationProblemDetails(
                    context.HttpContext,
                    context.ModelState,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "BadRequest",
                    detail: "Request validation failed.",
                    instance: context.HttpContext.Request.Path
                );

                EnrichProblemDetails(
                    context.HttpContext,
                    validationProblemDetails);

                return new BadRequestObjectResult(validationProblemDetails);
            };
        });

        return services;
    }

    public static void EnrichProblemDetails(
        HttpContext httpContext,
        ProblemDetails problemDetails)
    {
        problemDetails.Instance = httpContext.Request.Path;

        problemDetails.Extensions["httpMethod"] = httpContext.Request.Method;
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
    }
}