using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.Identity.API.Extensions;
using PiggyApp.Identity.API.Middlewares;
using PiggyApp.Identity.Application.Extensions;
using PiggyApp.Identity.Infrastructure.Extensions;

namespace PiggyApp.Identity.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.AddServiceDefaults();
            builder.Services.AddServiceDiscovery();
            builder.Services.ConfigureHttpClientDefaults(http =>
            {
                http.AddServiceDiscovery();
            });

            builder.AddPresentation();
            builder.Services.AddApplication();
            builder.AddInfrastructure();
            builder.Services.AddSharedInfrastructure();

            var app = builder.Build();

            app.MapDefaultEndpoints();
            app.AddGrpc();

            app.Services.ApplyMigrations();

            if (app.Environment.IsDevelopment())
            {
                // /swagger || /openapi/v1.json
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ErrorHandlingMiddleware>();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
