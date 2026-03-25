using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class SessionsRepository(PiggyAppDbContext dbContext) : ISessionsRepository
    {
        public async Task<Session?> GetActiveByUserIdAndDeviceIdAsync(
            Guid userId, Guid deviceId, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .SingleOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.DeviceId == deviceId &&
                    s.RevokedAt == null &&
                    s.ExpiresAt > DateTimeOffset.UtcNow, ct);
        }

        public async Task<Session?> GetByRefreshTokenHash(string refreshTokenHash, CancellationToken ct) =>
            await dbContext.Sessions.FirstOrDefaultAsync(s => s.RefreshTokenHash == refreshTokenHash, ct);

        public async Task CreateSessionAsync(Session session, CancellationToken ct) =>
            await dbContext.Sessions.AddAsync(session, ct);
    }
}
