using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal sealed class ThreadsDbContextFactory : IDesignTimeDbContextFactory<ThreadsDbContext>
    {
        public ThreadsDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__piggyapp-threads")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyAppThreadsDesignTime;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<ThreadsDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new ThreadsDbContext(options);
        }
    }
}
