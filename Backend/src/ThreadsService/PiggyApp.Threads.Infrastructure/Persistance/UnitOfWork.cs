using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PiggyApp.Threads.Application.Abstractions.Persistance;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal sealed class UnitOfWork(
        ThreadsDbContext dbContext,
        ILogger<UnitOfWork> logger) : IUnitOfWork
    {
        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                logger.LogWarning(
                    exception,
                    "The persisted data was changed by another request.");
                throw new PersistenceConcurrencyException(
                    "The persisted data was changed by another request.",
                    exception);
            }
            catch (DbUpdateException exception)
            {
                logger.LogWarning(
                    exception,
                    "The persisted data conflicts with an existing record.");
                throw new PersistenceConflictException(
                    "The persisted data conflicts with an existing record.",
                    exception);
            }
        }
    }
}
