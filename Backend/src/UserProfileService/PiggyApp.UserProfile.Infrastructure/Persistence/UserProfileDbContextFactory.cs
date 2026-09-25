using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.UserProfile.Infrastructure.Persistence
{
    public sealed class UserProfileDbContextFactory : IDesignTimeDbContextFactory<UserProfileDbContext>
    {
        public UserProfileDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__piggyapp-user-profile")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyAppUserProfileDesignTime;Trusted_Connection=True;TrustServerCertificate=True";

            return new UserProfileDbContext(new DbContextOptionsBuilder<UserProfileDbContext>()
                .UseSqlServer(connectionString)
                .Options);
        }
    }
}
