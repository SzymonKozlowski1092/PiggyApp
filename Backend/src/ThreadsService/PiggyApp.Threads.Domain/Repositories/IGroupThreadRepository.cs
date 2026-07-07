using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IGroupThreadRepository
    {
        Task<GroupThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<GroupThread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default);

        Task<(IEnumerable<GroupThread>, int)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            string? sortBy,
            SortDirection? sortDirection,
            CancellationToken ct = default);

        Task CreateAsync(GroupThread groupThread, CancellationToken cancellationToken = default);
    }
}
