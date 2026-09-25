using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Identity.Infrastructure.Persistence
{
    internal sealed class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        public IdentityDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__piggyapp-identity")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyAppExpensesDesignTime;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<IdentityDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new IdentityDbContext(options);
        }
    }
}
