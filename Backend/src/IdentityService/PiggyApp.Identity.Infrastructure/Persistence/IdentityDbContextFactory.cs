using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Identity.Infrastructure.Persistence
{
    internal sealed class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        public IdentityDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PiggyApp")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyApp;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<IdentityDbContext>()
                .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityDbContext.Schema))
                .Options;

            return new IdentityDbContext(options);
        }
    }
}
