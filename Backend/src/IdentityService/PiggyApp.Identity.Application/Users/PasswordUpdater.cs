using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Users;

internal sealed class PasswordUpdater(
    IPasswordHasherService passwordHasher, ISessionsRepository sessionsRepository)
{
    public async Task UpdateAsync(User user, string newPassword, DateTimeOffset now, CancellationToken cancellationToken)
    {
        user.PasswordHash = passwordHasher.Hash(user, newPassword);
        user.UpdatedAt = now;

        var sessions = await sessionsRepository.GetAllActiveByUserId(user.Id, cancellationToken);
        foreach (var session in sessions)
            session.RevokedAt = now;
    }
}
