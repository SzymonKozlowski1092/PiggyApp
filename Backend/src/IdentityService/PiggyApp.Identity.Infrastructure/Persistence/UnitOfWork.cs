using PiggyApp.Identity.Application.Abstractions.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace PiggyApp.Identity.Infrastructure.Persistence
{
    public sealed class UnitOfWork(IdentityDbContext dbContext) : IUnitOfWork
    {
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is SqlException { Number: 2601 or 2627 } sqlException &&
                sqlException.Message.Contains("'IX_Users_Email'", StringComparison.Ordinal))
            {
                throw new EmailAlreadyInUseException(exception);
            }
        }

        public Task<T> ExecuteForUserAsync<T>(
            Guid userId, Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken) =>
            dbContext.Database.CreateExecutionStrategy().ExecuteAsync(async ct =>
            {
                dbContext.ChangeTracker.Clear();
                await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

                // Credential changes and session issuance take the same lock until commit.
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT [Id] FROM [identity].[Users] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {userId}", ct);

                var result = await operation(ct);
                await transaction.CommitAsync(ct);
                return result;
            }, cancellationToken);
    }
}
