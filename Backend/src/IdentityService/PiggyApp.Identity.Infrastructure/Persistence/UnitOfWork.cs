using PiggyApp.Identity.Application.Abstractions.Persistence;

namespace PiggyApp.Identity.Infrastructure.Persistence
{
    public sealed class UnitOfWork(IdentityDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => 
            dbContext.SaveChangesAsync(cancellationToken);
    }
}