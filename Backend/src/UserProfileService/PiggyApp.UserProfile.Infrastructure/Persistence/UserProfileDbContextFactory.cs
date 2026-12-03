using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.UserProfile.Infrastructure.Persistence
{
    public sealed class UserProfileDbContextFactory : IDesignTimeDbContextFactory<UserProfileDbContext>
    {
        public UserProfileDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PiggyApp")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyApp;Trusted_Connection=True;TrustServerCertificate=True";

            return new UserProfileDbContext(new DbContextOptionsBuilder<UserProfileDbContext>()
                .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", UserProfileDbContext.Schema))
                .Options);
        }
    }
}
