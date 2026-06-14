namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IThreadRepository
    {
        Task<Domain.Entities.Thread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Domain.Entities.Thread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateAsync(Domain.Entities.Thread thread, CancellationToken ct = default);
    }
}
