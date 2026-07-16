using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IContactThreadRepository
    {
        Task<bool> ExistsBetweenProfilesAsync(
            Guid firstProfileId,
            Guid secondProfileId,
            CancellationToken cancellationToken = default);

        Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default);
    }
}
