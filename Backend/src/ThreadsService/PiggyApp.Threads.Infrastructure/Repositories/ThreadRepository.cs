using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ThreadRepository(ThreadsDbContext dbContext) : IThreadRepository
    {
        public async Task<Domain.Entities.Thread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await dbContext.Threads
                .Include(t => t.ThreadType)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        public async Task<Domain.Entities.Thread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default) =>
            await dbContext.Threads
                .Include(t => t.ThreadType)
                .Include(t => t.ThreadMembers)
                    .ThenInclude(tm => tm.Role)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        public async Task CreateAsync(Domain.Entities.Thread thread, CancellationToken ct = default) =>
            await dbContext.Threads.AddAsync(thread, ct);
    }
}
