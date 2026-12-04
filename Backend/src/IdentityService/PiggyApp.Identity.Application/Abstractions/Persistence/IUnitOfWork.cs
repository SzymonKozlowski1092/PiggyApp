namespace PiggyApp.Identity.Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<T> ExecuteForUserAsync<T>(
            Guid userId, Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken);
    }
}
