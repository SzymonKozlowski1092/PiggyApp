using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface ISessionsRepository
    {
        Task<Session?> GetActiveByUserIdAndDeviceIdAsync(Guid userId, Guid deviceId, CancellationToken ct = default);
        Task<Session?> GetByRefreshTokenHash(string refreshTokenHash, CancellationToken ct = default);

        Task CreateSessionAsync(Session session, CancellationToken ct = default);
    }
}
