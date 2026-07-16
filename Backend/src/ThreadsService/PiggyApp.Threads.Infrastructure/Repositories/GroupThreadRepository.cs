using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class GroupThreadRepository(ThreadsDbContext dbContext) : IGroupThreadRepository
    {
        public async Task CreateAsync(GroupThread groupThread, CancellationToken cancellationToken = default) =>
            await dbContext.GroupThreads.AddAsync(groupThread, cancellationToken);

        public async Task<GroupThread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default) => await dbContext.GroupThreads
                .Include(gt => gt.Members)
                    .ThenInclude(m => m.Role)
                .Include(gt => gt.ThreadType)
                .FirstOrDefaultAsync(
                    gt => gt.Id == id && gt.DeletedAt == null,
                    cancellationToken);
    }
}
