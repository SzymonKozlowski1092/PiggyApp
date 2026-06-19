using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class GroupThreadRepository(ThreadsDbContext dbContext) : IGroupThreadRepository
    {
        public async Task<GroupThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await dbContext.GroupThreads
                .Include(groupThread => groupThread.ThreadType)
                .FirstOrDefaultAsync(groupThread => groupThread.Id == id && groupThread.DeletedAt == null, cancellationToken);

        public async Task<GroupThread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default) =>
            await dbContext.GroupThreads
                .Include(groupThread => groupThread.ThreadType)
                .Include(groupThread => groupThread.Members)
                    .ThenInclude(member => member.Role)
                .FirstOrDefaultAsync(groupThread => groupThread.Id == id && groupThread.DeletedAt == null, cancellationToken);

        public async Task CreateAsync(GroupThread groupThread, CancellationToken cancellationToken = default) =>
            await dbContext.GroupThreads.AddAsync(groupThread, cancellationToken);
    }
}
