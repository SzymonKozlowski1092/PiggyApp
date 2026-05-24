using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Identity.Application.Abstractions;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class SessionsRepository(
        IdentityDbContext dbContext, 
        IDateTimeProvider dateTimeProvider) : ISessionsRepository
    {
        public async Task<Session?> GetActiveByUserIdAndDeviceIdAsync(
            Guid userId, Guid deviceId, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .SingleOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.DeviceId == deviceId &&
                    s.RevokedAt == null &&
                    s.ExpiresAt > dateTimeProvider.UtcNow, ct);
        }

        public async Task<Session?> GetByRefreshTokenHash(string refreshTokenHash, CancellationToken ct) =>
            await dbContext.Sessions.SingleOrDefaultAsync(s => s.RefreshTokenHash == refreshTokenHash, ct);

        public async Task<Session?> GetActiveByDeviceId(Guid deviceId, CancellationToken ct) =>
            await dbContext.Sessions.SingleOrDefaultAsync(s => 
            s.DeviceId == deviceId &&
            s.RevokedAt == null &&
            s.ExpiresAt > dateTimeProvider.UtcNow, ct);

        public async Task<List<Session>> GetAllActiveByUserId(Guid userId, CancellationToken ct = default) =>
            await dbContext.Sessions.Where(s => s.UserId == userId).ToListAsync();

        public async Task CreateSessionAsync(Session session, CancellationToken ct) =>
            await dbContext.Sessions.AddAsync(session, ct);
    }
}
