using MediatR;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Application.Users;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Identity.Application.Authentication.Commands.ResetPassword;

internal sealed class ResetPasswordCommandHandler(
    IUsersRepository usersRepository,
    IVerificationCodesRepository codesRepository,
    IVerificationCodeService codeService,
    PasswordUpdater passwordUpdater,
    IDateTimeProvider dateTimeProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetPasswordCommand, ApplicationResult>
{
    public async Task<ApplicationResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = await usersRepository.GetIdByEmailAsync(request.Email, cancellationToken);
        if (userId is not Guid id)
            return InvalidCode();

        return await unitOfWork.ExecuteForUserAsync(id,
            ct => ResetAsync(id, request, ct), cancellationToken);
    }

    private async Task<ApplicationResult> ResetAsync(
        Guid userId, ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is not { Status: AccountStatus.Active, DeletedAt: null } || user.Id != userId)
            return InvalidCode();

        var code = await codesRepository.GetLatestByUserAndTypeAsync(
            userId, VerificationCodeTypeIds.PasswordReset, cancellationToken);
        var now = dateTimeProvider.UtcNow;
        if (code is null || code.UsedAt is not null || code.ExpiresAt <= now || code.AttemptCount >= code.Type.MaxAttempts)
            return InvalidCode();

        if (!codeService.VerifyCode(userId, request.Code, code.CodeHash))
        {
            code.AttemptCount++;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return InvalidCode();
        }

        code.UsedAt = now;
        user.FailedLoginAttempts = 0;
        await passwordUpdater.UpdateAsync(user, request.NewPassword, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ApplicationResult.Success();
    }

    private static ApplicationResult InvalidCode() =>
        ApplicationResult.Failure(new BadRequest("The password reset code is invalid or expired."));
}
