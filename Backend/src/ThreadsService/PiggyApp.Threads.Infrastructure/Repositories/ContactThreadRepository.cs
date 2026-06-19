using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ContactThreadRepository(ThreadsDbContext dbContext) : IContactThreadRepository
    {
        public async Task<ContactThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads
                .Include(contactThread => contactThread.ThreadType)
                .FirstOrDefaultAsync(contactThread => contactThread.Id == id && contactThread.DeletedAt == null, cancellationToken);

        public async Task<ContactThread?> GetByUsersAsync(
            Guid firstUserId,
            Guid secondUserId,
            CancellationToken cancellationToken = default)
        {
            var (higherId, lowerId) = ContactThread.OrderUserIds(firstUserId, secondUserId);

            return await dbContext.ContactThreads
                .Include(contactThread => contactThread.ThreadType)
                .FirstOrDefaultAsync(
                    contactThread => contactThread.UserHigherId == higherId &&
                                     contactThread.UserLowerId == lowerId &&
                                     contactThread.DeletedAt == null,
                    cancellationToken);
        }

        public async Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads.AddAsync(contactThread, cancellationToken);
    }
}
