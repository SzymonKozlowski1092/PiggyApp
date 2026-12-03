using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using PiggyApp.Expenses.Api;
using PiggyApp.Expenses.Infrastructure.Extensions;
using PiggyApp.Identity.API;
using PiggyApp.Identity.Infrastructure.Extensions;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.Shared.Utils.Api.Middlewares;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Infrastructure.Extensions;
using PiggyApp.Threads.API;
using PiggyApp.Threads.Infrastructure.Extensions;
using PiggyApp.UserProfile.API;
using PiggyApp.UserProfile.Infrastructure.Extensions;
using ExpensesMigrations = PiggyApp.Expenses.Infrastructure.Extensions.MigrationExtensions;
using IdentityMigrations = PiggyApp.Identity.Infrastructure.Extensions.MigrationExtensions;
using ThreadsMigrations = PiggyApp.Threads.Infrastructure.Extensions.MigrationExtensions;
using UserProfileMigrations = PiggyApp.UserProfile.Infrastructure.Extensions.MigrationExtensions;

namespace PiggyApp.Backend;

public static class Program
{
    public static async Task Main(string[] args)
    {
        const string migrateCommand = "--migrate";
        var migrateOnly = args.Contains(migrateCommand, StringComparer.Ordinal);
        var builder = WebApplication.CreateBuilder(args.Where(arg => arg != migrateCommand).ToArray());
        if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("PiggyApp")))
            throw new InvalidOperationException("Set ConnectionStrings:PiggyApp before starting PiggyApp.");

        if (migrateOnly)
        {
            builder.Services.AddIdentityPersistence(builder.Configuration);
            builder.Services.AddUserProfilePersistence(builder.Configuration);
            builder.Services.AddThreadsPersistence(builder.Configuration);
            builder.Services.AddExpensesPersistence(builder.Configuration);
            await using var migrationApp = builder.Build();
            await MigrateDatabaseAsync(migrationApp.Services);
            return;
        }

        ConfigureServices(builder);
        await using var app = builder.Build();
        ConfigureApplication(app);

        if (app.Configuration.GetValue("Database:ApplyMigrationsOnStartup", app.Environment.IsDevelopment()))
            await MigrateDatabaseAsync(app.Services);

        await app.RunAsync();
    }

    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, HttpUserContext>();
        services.AddSharedInfrastructure();
        services.ConfigureHttpClientDefaults(http => http.AddStandardResilienceHandler());
        services.AddScoped<ErrorHandlingMiddleware>();
        services.AddScoped<UnexpectedErrorMiddleware>();
        services.AddSharedProblemDetails();
        services.AddHealthChecks();

        var mvc = services.AddControllers();
        mvc.AddIdentityModule(builder);
        mvc.AddUserProfileModule(builder);
        mvc.AddThreadsModule(builder);
        mvc.AddExpensesModule(builder);

        if (builder.Environment.IsDevelopment())
        {
            services.AddOpenApi();
            services.AddSwaggerGen(options =>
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
    }

    public static void ConfigureApplication(WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseHttpsRedirection();
        }

        app.UseRouting();
        app.UseWhen(context => IsModuleRequest(context, typeof(ExpensesModule)),
            branch => branch.UseMiddleware<ErrorHandlingMiddleware>());
        app.UseWhen(context => IsModuleRequest(context, typeof(IdentityModule))
            || IsModuleRequest(context, typeof(ThreadsModule)),
            branch => branch.UseMiddleware<UnexpectedErrorMiddleware>());
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health").AllowAnonymous();
        app.MapHealthChecks("/alive").AllowAnonymous();
        app.MapControllers();
    }

    private static bool IsModuleRequest(HttpContext context, Type module) =>
        context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>()?.ControllerTypeInfo.Assembly
            == module.Assembly;

    private static async Task MigrateDatabaseAsync(IServiceProvider services)
    {
        await IdentityMigrations.ApplyMigrationsAsync(services);
        await UserProfileMigrations.ApplyMigrationsAsync(services);
        await ThreadsMigrations.ApplyMigrationsAsync(services);
        await ExpensesMigrations.ApplyMigrationsAsync(services);
    }
}
