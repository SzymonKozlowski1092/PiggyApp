using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Expenses.Infrastructure.Extensions;
using PiggyApp.Identity.Infrastructure.Extensions;
using PiggyApp.Threads.Infrastructure.Extensions;
using PiggyApp.UserProfile.Infrastructure.Extensions;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class DatabaseSchemaTests
{
    [Fact]
    public void ModuleMigrations_TargetOneDatabaseWithSeparateTablesAndHistory()
    {
        const string connectionString = "Server=localhost;Database=PiggyApp;User ID=test;Password=test";
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:PiggyApp"] = connectionString }).Build();
        var services = new ServiceCollection()
            .AddIdentityPersistence(configuration)
            .AddUserProfilePersistence(configuration)
            .AddThreadsPersistence(configuration)
            .AddExpensesPersistence(configuration);
        var contextTypes = services.Select(service => service.ServiceType)
            .Where(type => type.IsSubclassOf(typeof(DbContext))).ToArray();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var contexts = contextTypes.Select(type => (DbContext)scope.ServiceProvider.GetRequiredService(type))
            .ToDictionary(context => context.Model.GetDefaultSchema()!, StringComparer.Ordinal);

        Assert.Equal(4, contexts.Count);
        AssertSchema("identity", "Users");
        AssertSchema("user_profile", "Profiles");
        AssertSchema("threads", "Threads");
        AssertSchema("expenses", "Expenses");

        void AssertSchema(string schema, string table)
        {
            var context = contexts[schema];
            var connection = context.Database.GetDbConnection();
            Assert.Equal("localhost", connection.DataSource);
            Assert.Equal("PiggyApp", connection.Database);
            Assert.False(context.Database.HasPendingModelChanges());
            var script = context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
            Assert.Contains($"CREATE TABLE [{schema}].[{table}]", script);
            Assert.Contains($"CREATE TABLE [{schema}].[__EFMigrationsHistory]", script);
        }
    }
}
