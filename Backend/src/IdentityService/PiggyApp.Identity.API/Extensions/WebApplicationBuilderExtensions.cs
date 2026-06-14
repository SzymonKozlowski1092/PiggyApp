using Microsoft.OpenApi;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Identity.API.GrpcServices;
using PiggyApp.Identity.API.Middlewares;

namespace PiggyApp.Identity.API.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static void AddPresentation(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            builder.Services.AddSharedProblemDetails();
            builder.Services.AddGrpc();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ErrorHandlingMiddleware>();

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
            app.MapGrpcService<UsersGrpcService>();

            app.MapGet("/", () => "gRPC UsersService is running");

            return app;
        }
    }
}
