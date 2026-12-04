using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Domain.Repositories
{
    public interface ISessionsRepository
    {
        Task<Session?> GetActiveByUserIdAndDeviceIdAsync(Guid userId, Guid deviceId, CancellationToken ct = default);
        Task<Session?> GetByRefreshTokenHash(string refreshTokenHash, CancellationToken ct = default);
        Task<Guid?> GetUserIdByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken ct = default);
        Task<Session?> GetActiveByDeviceId(Guid deviceId, CancellationToken ct = default);
        Task<List<Session>> GetAllActiveByUserId(Guid userId, CancellationToken ct = default);
        Task CreateSessionAsync(Session session, CancellationToken ct = default);
    }
}
