using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Domain.Constants;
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

        public async Task<(IEnumerable<ContactThread> Contacts, int TotalCount)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            string? sortBy,
            SortDirection sortDirection,
            CancellationToken cancellationToken = default)
        {
            var normalizedSearchPhrase = string.IsNullOrWhiteSpace(searchPhrase)
                ? null
                : searchPhrase.Trim().ToLowerInvariant();

            var baseQuery = dbContext.ContactThreads
                .AsNoTracking()
                .Where(contact =>
                    contact.DeletedAt == null &&
                    (contact.UserHigherId == userId || contact.UserLowerId == userId) &&
                    (normalizedSearchPhrase == null ||
                     (contact.UserHigherId == userId &&
                      EF.Property<string?>(contact, nameof(ContactThread.CustomNameForHigherUser)) != null &&
                      EF.Property<string?>(contact, nameof(ContactThread.CustomNameForHigherUser))!
                          .ToLower()
                          .Contains(normalizedSearchPhrase)) ||
                     (contact.UserLowerId == userId &&
                      EF.Property<string?>(contact, nameof(ContactThread.CustomNameForLowerUser)) != null &&
                      EF.Property<string?>(contact, nameof(ContactThread.CustomNameForLowerUser))!
                          .ToLower()
                          .Contains(normalizedSearchPhrase))));

            var totalCount = await baseQuery.CountAsync(cancellationToken);

            IOrderedQueryable<ContactThread> orderedQuery = (sortBy, sortDirection) switch
            {
                (nameof(ContactThread.UpdatedAt), SortDirection.Ascending) =>
                    baseQuery.OrderBy(contact => contact.UpdatedAt),
                (nameof(ContactThread.UpdatedAt), SortDirection.Descending) =>
                    baseQuery.OrderByDescending(contact => contact.UpdatedAt),
                (GetPagedMyContactsSortFields.Name, SortDirection.Ascending) =>
                    baseQuery.OrderBy(contact => contact.UserHigherId == userId
                        ? EF.Property<string?>(contact, nameof(ContactThread.CustomNameForHigherUser))
                        : EF.Property<string?>(contact, nameof(ContactThread.CustomNameForLowerUser))),
                (GetPagedMyContactsSortFields.Name, SortDirection.Descending) =>
                    baseQuery.OrderByDescending(contact => contact.UserHigherId == userId
                        ? EF.Property<string?>(contact, nameof(ContactThread.CustomNameForHigherUser))
                        : EF.Property<string?>(contact, nameof(ContactThread.CustomNameForLowerUser))),
                _ => baseQuery.OrderByDescending(contact => contact.UpdatedAt)
            };

            var contacts = await orderedQuery
                .ThenBy(contact => contact.Id)
                .Skip(pageSize * (pageNumber - 1))
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (contacts, totalCount);
        }

        public async Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default) =>
            await dbContext.ContactThreads.AddAsync(contactThread, cancellationToken);
    }
}
