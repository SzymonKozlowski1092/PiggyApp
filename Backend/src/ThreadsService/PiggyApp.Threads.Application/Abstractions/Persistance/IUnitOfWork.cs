namespace PiggyApp.Threads.Application.Abstractions.Persistance
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
