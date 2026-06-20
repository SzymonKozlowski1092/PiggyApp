using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.UserProfile.API.Extensions;
using PiggyApp.UserProfile.Application.Extensions;
using PiggyApp.UserProfile.Infrastructure.Extensions;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.API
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

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            app.MapDefaultEndpoints();
            app.AddGrpc();

            app.Services.ApplyMigrationsAsync();

            if (app.Environment.IsDevelopment())
            {
                // /swagger || /openapi/v1.json
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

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
