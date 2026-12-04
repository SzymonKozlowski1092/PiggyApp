using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Identity.Application.Users.Commands.ChangePassword
{
    internal class ChangePasswordCommandHandler(
        IUsersRepository usersRepository,
        IVerificationCodesRepository codesRepository,
        IPasswordHasherService passwordService,
        PasswordUpdater passwordUpdater,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ILogger<ChangePasswordCommandHandler> logger)
        : IRequestHandler<ChangePasswordCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(
            ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || userContext.UserId is not Guid userId)
            {
                logger.LogWarning("Unauthenticated user tried to change password");
                return ApplicationResult.Failure(
                    new Unauthorized("You do not have access to that operation"));
            }

            var snapshot = await usersRepository.GetSnapshotByIdAsync(userId, cancellationToken);
            if (snapshot is null)
            {
                logger.LogWarning("User {UserId} was not found during password change", userId);
                return ApplicationResult.Failure(
                    new Unauthorized("You do not have access to that operation"));
            }

            if (!passwordService.Verify(snapshot, snapshot.PasswordHash, request.oldPassword))
            {
                logger.LogWarning("Password change for user {UserId} failed current password verification", userId);
                return ApplicationResult.Failure(new Forbidden("Wrong password"));
            }

            return await unitOfWork.ExecuteForUserAsync(userId,
                ct => UpdatePasswordAsync(userId, snapshot.PasswordHash, request.newPassword, ct), cancellationToken);
        }

        private async Task<ApplicationResult> UpdatePasswordAsync(
            Guid userId, string originalPasswordHash, string newPassword, CancellationToken cancellationToken)
        {
            var user = await usersRepository.GetByIdAsync(userId, cancellationToken);
            if (user is null)
                return ApplicationResult.Failure(new Unauthorized("You do not have access to that operation"));

            if (!string.Equals(user.PasswordHash, originalPasswordHash, StringComparison.Ordinal))
                return ApplicationResult.Failure(new Conflict("The password was changed by another request. Try again with the current password."));

            var now = dateTimeProvider.UtcNow;
            var resetCode = await codesRepository.GetLatestByUserAndTypeAsync(
                userId, VerificationCodeTypeIds.PasswordReset, cancellationToken);
            if (resetCode is { UsedAt: null } && resetCode.ExpiresAt > now)
                resetCode.UsedAt = now;

            await passwordUpdater.UpdateAsync(user, newPassword, now, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult.Success();
        }
    }
}
