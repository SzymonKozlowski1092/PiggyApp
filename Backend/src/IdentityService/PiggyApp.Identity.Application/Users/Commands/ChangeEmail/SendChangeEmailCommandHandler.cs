using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Identity.Application.Users.Commands.ChangeEmail;

internal sealed class SendChangeEmailCommandHandler(
    IUserContext userContext,
    IUsersRepository usersRepository,
    IVerificationCodesRepository codesRepository,
    IVerificationCodeService codeService,
    IEmailSender emailSender,
    IDateTimeProvider dateTimeProvider,
    IUnitOfWork unitOfWork,
    ILogger<SendChangeEmailCommandHandler> logger) : IRequestHandler<SendChangeEmailCommand, ApplicationResult>
{
    private const int CodeLifetimeMinutes = 10;

    public async Task<ApplicationResult> Handle(SendChangeEmailCommand request, CancellationToken cancellationToken)
    {
        if (!userContext.IsAuthenticated || userContext.UserId is not Guid userId)
            return ApplicationResult.Failure(new Unauthorized("You do not have access to that operation"));

        var newEmail = request.NewEmail.Trim();
        var codeId = Guid.NewGuid();
        var code = codeService.Generate(6);
        var issueResult = await unitOfWork.ExecuteForUserAsync(userId, async ct =>
        {
            var user = await usersRepository.GetByIdAsync(userId, ct);
            if (user is not { Status: AccountStatus.Active, DeletedAt: null })
                return ApplicationResult<bool>.Failure(new Unauthorized("You do not have access to that operation"));

            var emailOwner = await usersRepository.GetIdByEmailAsync(newEmail, ct);
            if (emailOwner == user.Id || string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
                return ApplicationResult<bool>.Failure(new BadRequest("The new email must differ from the current email."));

            if (emailOwner is not null)
                return ApplicationResult<bool>.Failure(new Conflict("A user with this email already exists."));

            var previousCode = await codesRepository.GetLatestByUserAndTypeAsync(userId, VerificationCodeTypeIds.EmailChange, ct);
            if (previousCode?.Id == codeId)
                return ApplicationResult<bool>.Success(true);

            var now = dateTimeProvider.UtcNow;
            if (previousCode is { UsedAt: null } && previousCode.ExpiresAt > now &&
                string.Equals(previousCode.TargetEmail, newEmail, StringComparison.OrdinalIgnoreCase))
                return ApplicationResult<bool>.Success(false);

            if (previousCode is not null)
            {
                while (codeService.VerifyCode(userId, code, previousCode.CodeHash))
                    code = codeService.Generate(6);

                codesRepository.Remove(previousCode);
            }

            await codesRepository.CreateAsync(new VerificationCode
            {
                Id = codeId,
                UserId = userId,
                TypeId = VerificationCodeTypeIds.EmailChange,
                TargetEmail = newEmail,
                CodeHash = codeService.HashCode(userId, code),
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(CodeLifetimeMinutes)
            }, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return ApplicationResult<bool>.Success(true);
        }, cancellationToken);

        if (issueResult.IsFailure)
            return ApplicationResult.Failure(issueResult.Error!);

        if (!issueResult.Data)
            return ApplicationResult.Success();

        try
        {
            await emailSender.SendAsync(new EmailMessage
            {
                To = newEmail,
                Subject = "Kod zmiany adresu e-mail w PiggyApp",
                TextBody = $"Twój kod zmiany adresu e-mail to {code}. Kod jest ważny przez {CodeLifetimeMinutes} minut.",
                HtmlBody = $"<p>Twój kod zmiany adresu e-mail to <strong>{code}</strong>.</p><p>Kod jest ważny przez {CodeLifetimeMinutes} minut.</p>"
            }, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not deliver the email change code for user {UserId}", userId);
            await RemoveUndeliveredCodeAsync(userId, codeId);
            cancellationToken.ThrowIfCancellationRequested();
            return ApplicationResult.Failure(new InternalServerError("Could not send the email change code. Try again."));
        }

        return ApplicationResult.Success();
    }

    private async Task RemoveUndeliveredCodeAsync(Guid userId, Guid codeId)
    {
        try
        {
            await unitOfWork.ExecuteForUserAsync(userId, async ct =>
            {
                var code = await codesRepository.GetByIdAsync(codeId, ct);
                if (code is not { UsedAt: null })
                    return 0;

                codesRepository.Remove(code);
                return await unitOfWork.SaveChangesAsync(ct);
            }, CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not clear undelivered email change code {CodeId}", codeId);
        }
    }
}
