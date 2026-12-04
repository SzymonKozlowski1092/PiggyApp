using Microsoft.EntityFrameworkCore;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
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
            Guid userId, Guid deviceId, CancellationToken ct = default) =>
            await ActiveSessions(dateTimeProvider.UtcNow)
                .SingleOrDefaultAsync(s => s.UserId == userId && s.DeviceId == deviceId, ct);

        public async Task<Session?> GetByRefreshTokenHash(string refreshTokenHash, CancellationToken ct) =>
            await dbContext.Sessions.SingleOrDefaultAsync(s => s.RefreshTokenHash == refreshTokenHash, ct);

        public Task<Guid?> GetUserIdByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken ct) =>
            dbContext.Sessions.Where(s => s.RefreshTokenHash == refreshTokenHash)
                .Select(s => (Guid?)s.UserId).SingleOrDefaultAsync(ct);

        public async Task<Session?> GetActiveByDeviceId(Guid deviceId, CancellationToken ct) =>
            await ActiveSessions(dateTimeProvider.UtcNow).SingleOrDefaultAsync(s => s.DeviceId == deviceId, ct);

        public async Task<List<Session>> GetAllActiveByUserId(Guid userId, CancellationToken ct = default) =>
            await ActiveSessions(dateTimeProvider.UtcNow).Where(s => s.UserId == userId).ToListAsync(ct);

        public async Task CreateSessionAsync(Session session, CancellationToken ct) =>
            await dbContext.Sessions.AddAsync(session, ct);

        private IQueryable<Session> ActiveSessions(DateTimeOffset now) =>
            dbContext.Sessions.Where(s => s.RevokedAt == null && s.ExpiresAt > now);
    }
}
