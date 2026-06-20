using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IContactThreadRepository
    {
        Task<ContactThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ContactThread?> GetByUsersAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken = default);

        Task<(IEnumerable<ContactThread> Contacts, int TotalCount)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            string? sortBy,
            SortDirection sortDirection,
            CancellationToken cancellationToken = default);

        Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default);
    }
}
