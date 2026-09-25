using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class ThreadRepository(ThreadsDbContext dbContext) : IThreadRepository
    {
        public async Task<DomainThread?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            await dbContext.Threads
                .Include(thread => thread.ThreadType)
                .FirstOrDefaultAsync(
                    thread => thread.Id == id && thread.DeletedAt == null,
                    cancellationToken);

        public async Task<DomainThread?> GetByIdWithMembersAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            await dbContext.Threads
                .Include(thread => thread.ThreadType)
                .Include(thread => thread.Members.Where(member => member.DeletedAt == null))
                    .ThenInclude(member => member.Role)
                .FirstOrDefaultAsync(
                    thread => thread.Id == id && thread.DeletedAt == null,
                    cancellationToken);

        public async Task<DomainThread?> GetByIdWithAllMembersAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            await dbContext.Threads
                .AsNoTracking()
                .Include(thread => thread.Members)
                .FirstOrDefaultAsync(
                    thread => thread.Id == id && thread.DeletedAt == null,
                    cancellationToken);

        public async Task<(IEnumerable<DomainThread> Threads, int TotalCount)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            ThreadTypeFilter? threadType,
            CancellationToken cancellationToken = default)
        {
            var normalizedSearchPhrase = string.IsNullOrWhiteSpace(searchPhrase)
                ? null
                : searchPhrase.Trim().ToLowerInvariant();

            var query = dbContext.Threads
                .AsNoTracking()
                .Where(thread =>
                    thread.DeletedAt == null &&
                    thread.Members.Any(member =>
                        member.ProfileId == userId &&
                        member.LeftAt == null &&
                        member.DeletedAt == null));

            if (threadType.HasValue)
            {
                query = query.Where(thread => thread.ThreadTypeId == (int)threadType.Value);
            }

            if (normalizedSearchPhrase is not null)
            {
                var matchingGroupIds = dbContext.GroupThreads
                    .AsNoTracking()
                    .Where(group => group.Name.Value.ToLower().Contains(normalizedSearchPhrase))
                    .Select(group => group.Id);

                var matchingContactIds = dbContext.ContactThreads
                    .AsNoTracking()
                    .Where(contact => contact.Members.Any(member =>
                        member.DeletedAt == null &&
                        member.LeftAt == null &&
                        (member.ProfileId == null || member.ProfileId != userId) &&
                        member.DisplayName.Value.ToLower().Contains(normalizedSearchPhrase)))
                    .Select(contact => contact.Id);

                query = query.Where(thread =>
                    matchingGroupIds.Contains(thread.Id) ||
                    matchingContactIds.Contains(thread.Id));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var threads = await query
                .Include(thread => thread.ThreadType)
                .Include(thread => thread.Members.Where(member => member.DeletedAt == null))
                .OrderByDescending(thread => thread.UpdatedAt)
                .ThenBy(thread => thread.Id)
                .Skip(pageSize * (pageNumber - 1))
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (threads, totalCount);
        }
    }
}
