using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PiggyApp.Threads.Application.Abstractions.Persistance;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal sealed class UnitOfWork(ThreadsDbContext dbContext) : IUnitOfWork
    {
        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                throw new PersistenceConcurrencyException(
                    "The persisted data was changed by another request.",
                    exception);
            }
        }
    }
}
