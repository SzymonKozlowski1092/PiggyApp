using PiggyApp.Identity.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace PiggyApp.Identity.Infrastructure.Persistence
{
    public sealed class UnitOfWork(IdentityDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            dbContext.SaveChangesAsync(cancellationToken);

        public Task<T> ExecuteForUserAsync<T>(
            Guid userId, Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken) =>
            dbContext.Database.CreateExecutionStrategy().ExecuteAsync(async ct =>
            {
                dbContext.ChangeTracker.Clear();
                await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

                // Password changes and session issuance take the same lock until commit.
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT [Id] FROM [identity].[Users] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {userId}", ct);

                var result = await operation(ct);
                await transaction.CommitAsync(ct);
                return result;
            }, cancellationToken);
    }
}
