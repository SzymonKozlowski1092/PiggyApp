using PiggyApp.Threads.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ContactThreadRepository(ThreadsDbContext dbContext) : IContactThreadRepository
    {
        public async Task<bool> ExistsBetweenProfilesAsync(
            Guid firstProfileId,
            Guid secondProfileId,
            CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads.AnyAsync(
                contact =>
                    contact.DeletedAt == null &&
                    contact.Members.Any(member =>
                        member.ProfileId == firstProfileId &&
                        member.LeftAt == null &&
                        member.DeletedAt == null) &&
                    contact.Members.Any(member =>
                        member.ProfileId == secondProfileId &&
                        member.LeftAt == null &&
                        member.DeletedAt == null),
                cancellationToken);

        public async Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads.AddAsync(contactThread, cancellationToken);
    }
}
