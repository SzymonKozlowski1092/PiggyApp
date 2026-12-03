using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal sealed class ThreadsDbContextFactory : IDesignTimeDbContextFactory<ThreadsDbContext>
    {
        public ThreadsDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PiggyApp")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyApp;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<ThreadsDbContext>()
                .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", ThreadsDbContext.Schema))
                .Options;

            return new ThreadsDbContext(options);
        }
    }
}
