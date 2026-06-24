using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Domain.Constants;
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
                .Include(groupThread => groupThread.Members.Where(m => m.DeletedAt == null))
                    .ThenInclude(member => member.Role)
                .FirstOrDefaultAsync(groupThread => groupThread.Id == id && groupThread.DeletedAt == null, cancellationToken);

        public async Task<(IEnumerable<GroupThread>, int)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            string? sortBy,
            SortDirection sortDirection,
            CancellationToken ct)
        {
            var normalizedSearchPhrase = string.IsNullOrWhiteSpace(searchPhrase)
                ? null
                : searchPhrase.Trim().ToLowerInvariant();

            var baseQuery = dbContext
                .GroupThreads
                .Include(gr => gr.ThreadType)
                .Where(gt =>
                    gt.DeletedAt == null &&
                    gt.Members.Any(m =>
                        m.ProfileId == userId &&
                        m.DeletedAt == null) &&
                        (normalizedSearchPhrase == null || EF.Property<string>(gt, nameof(GroupThread.Name)).ToLower().Contains(normalizedSearchPhrase)));

            var totalCount = await baseQuery.CountAsync(ct);

            IOrderedQueryable<GroupThread> orderedQuery = (sortBy, sortDirection) switch
            {
                (nameof(GroupThread.UpdatedAt), SortDirection.Ascending) =>
                    baseQuery.OrderBy(gt => gt.UpdatedAt),
                (nameof(GroupThread.UpdatedAt), SortDirection.Descending) =>
                    baseQuery.OrderByDescending(gt => gt.UpdatedAt),
                (nameof(GroupThread.Name), SortDirection.Ascending) =>
                    baseQuery.OrderBy(gt => gt.Name),
                (nameof(GroupThread.Name), SortDirection.Descending) =>
                    baseQuery.OrderByDescending(gt => gt.Name),
                _ => baseQuery.OrderByDescending(gt => gt.UpdatedAt)
            };

            var groups = await orderedQuery
                .ThenBy(gt => gt.Id)
                .Skip(pageSize * (pageNumber - 1))
                .Take(pageSize)
                .ToListAsync(ct);

            return (groups, totalCount);
        }

        public async Task CreateAsync(GroupThread groupThread, CancellationToken cancellationToken = default) =>
            await dbContext.GroupThreads.AddAsync(groupThread, cancellationToken);
    }
}
