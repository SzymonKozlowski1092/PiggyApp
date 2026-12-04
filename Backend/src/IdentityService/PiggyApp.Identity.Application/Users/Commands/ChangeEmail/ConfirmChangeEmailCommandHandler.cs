using MediatR;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Identity.Application.Users.Commands.ChangeEmail;

internal sealed class ConfirmChangeEmailCommandHandler(
    IUserContext userContext,
    IUsersRepository usersRepository,
    IVerificationCodesRepository codesRepository,
    IVerificationCodeService codeService,
    IDateTimeProvider dateTimeProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmChangeEmailCommand, ApplicationResult>
{
    public async Task<ApplicationResult> Handle(ConfirmChangeEmailCommand request, CancellationToken cancellationToken)
    {
        if (!userContext.IsAuthenticated || userContext.UserId is not Guid userId)
            return ApplicationResult.Failure(new Unauthorized("You do not have access to that operation"));

        try
        {
            return await unitOfWork.ExecuteForUserAsync(userId,
                ct => UpdateEmailAsync(userId, request.Code, ct), cancellationToken);
        }
        catch (EmailAlreadyInUseException)
        {
            return EmailTaken();
        }
    }

    private async Task<ApplicationResult> UpdateEmailAsync(Guid userId, string submittedCode, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { Status: AccountStatus.Active, DeletedAt: null })
            return ApplicationResult.Failure(new Unauthorized("You do not have access to that operation"));

        var code = await codesRepository.GetLatestByUserAndTypeAsync(userId, VerificationCodeTypeIds.EmailChange, cancellationToken);
        var now = dateTimeProvider.UtcNow;
        if (code?.TargetEmail is not string newEmail || code.UsedAt is not null ||
            code.ExpiresAt <= now || code.AttemptCount >= code.Type.MaxAttempts)
            return InvalidCode();

        if (!codeService.VerifyCode(userId, submittedCode, code.CodeHash))
        {
            code.AttemptCount++;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return InvalidCode();
        }

        if (await usersRepository.ExistsByEmailAsync(newEmail, cancellationToken))
            return EmailTaken();

        var resetCode = await codesRepository.GetLatestByUserAndTypeAsync(userId, VerificationCodeTypeIds.PasswordReset, cancellationToken);
        if (resetCode is not null && resetCode.ExpiresAt > now)
        {
            resetCode.UsedAt ??= now;
            resetCode.ExpiresAt = now;
        }

        user.Email = newEmail;
        user.EmailVerifiedAt = now;
        user.UpdatedAt = now;
        code.UsedAt = now;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ApplicationResult.Success();
    }

    private static ApplicationResult InvalidCode() =>
        ApplicationResult.Failure(new BadRequest("The email change code is invalid or expired."));

    private static ApplicationResult EmailTaken() =>
        ApplicationResult.Failure(new Conflict("A user with this email already exists."));
}
