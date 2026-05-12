using PiggyApp.UserProfile.Application.Abstractions.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Persistence
{
    public sealed class UnitOfWork(UserProfileDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            dbContext.SaveChangesAsync(cancellationToken);
    }
}
