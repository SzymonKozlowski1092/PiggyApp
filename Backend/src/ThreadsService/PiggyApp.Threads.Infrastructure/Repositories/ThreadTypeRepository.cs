using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ThreadTypeRepository(ThreadsDbContext dbContext) : IThreadTypeRepository
    {
        public async Task<ThreadType?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            await dbContext.ThreadTypes.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        public async Task<ThreadType?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
            await dbContext.ThreadTypes.FirstOrDefaultAsync(t => t.Code == code, cancellationToken);
    }
}
