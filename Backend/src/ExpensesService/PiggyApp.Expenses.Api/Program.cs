using PiggyApp.Backend.Shared.API.Middlewares;
using PiggyApp.Expenses.Api.Extensions;
using PiggyApp.Expenses.Application.Extensions;
using PiggyApp.Expenses.Infrastructure.Extensions;

namespace PiggyApp.Expenses.Api;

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

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.MapDefaultEndpoints();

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
