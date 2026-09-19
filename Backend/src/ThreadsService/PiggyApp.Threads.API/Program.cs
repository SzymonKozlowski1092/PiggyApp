using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.Threads.API.Extensions;
using PiggyApp.Threads.API.Middlewares;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Infrastructure.Extensions;

namespace PiggyApp.Threads.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.AddServiceDefaults();
            builder.Services.AddHttpContextAccessor();

            builder.AddPresentation();
            builder.Services.AddApplication();
            builder.AddInfrastructure();
            builder.Services.AddSharedInfrastructure();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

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
