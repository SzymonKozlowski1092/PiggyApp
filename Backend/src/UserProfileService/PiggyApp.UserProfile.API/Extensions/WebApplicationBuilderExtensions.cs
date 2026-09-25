using Microsoft.OpenApi;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.UserProfile.API.GrpcServices;
using PiggyApp.UserProfile.API.Middlewares;

namespace PiggyApp.UserProfile.API.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static void AddPresentation(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            builder.Services.AddSharedProblemDetails();
            builder.Services.AddGrpc();

            builder.Services.AddScoped<ErrorHandlingMiddleware>();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    Description = "JWT"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });
        }

        public static WebApplication AddGrpc(this WebApplication app)
        {
            app.MapGrpcService<ProfileGrpcService>();
            app.MapGrpcService<CurrencyGrpcService>();

            app.MapGet("/", () => "gRPC ProfileService is running");

            return app;
        }
    }
}
