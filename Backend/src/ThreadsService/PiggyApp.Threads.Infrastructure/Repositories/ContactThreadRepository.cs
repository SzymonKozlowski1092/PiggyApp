using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ContactThreadRepository(ThreadsDbContext dbContext) : IContactThreadRepository
    {
        public async Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads.AddAsync(contactThread, cancellationToken);
    }
}
