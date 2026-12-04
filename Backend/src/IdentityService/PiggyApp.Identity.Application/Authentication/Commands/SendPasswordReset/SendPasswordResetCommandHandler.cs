using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendPasswordReset;

internal sealed class SendPasswordResetCommandHandler(
    IUsersRepository usersRepository,
    IVerificationCodesRepository codesRepository,
    IVerificationCodeService codeService,
    IEmailSender emailSender,
    IDateTimeProvider dateTimeProvider,
    IUnitOfWork unitOfWork,
    ILogger<SendPasswordResetCommandHandler> logger) : IRequestHandler<SendPasswordResetCommand, ApplicationResult>
{
    private const int CodeLifetimeMinutes = 10;

    public async Task<ApplicationResult> Handle(SendPasswordResetCommand request, CancellationToken cancellationToken)
    {
        var userId = await usersRepository.GetIdByEmailAsync(request.Email, cancellationToken);
        if (userId is not Guid id)
            return ApplicationResult.Success();

        var codeId = Guid.NewGuid();
        var code = codeService.Generate(6);
        var destination = await unitOfWork.ExecuteForUserAsync(id,
            ct => IssueCodeAsync(id, request.Email, codeId, code, ct), cancellationToken);
        if (destination is null)
            return ApplicationResult.Success();

        try
        {
            await emailSender.SendAsync(new EmailMessage
            {
                To = destination,
                Subject = "Kod resetowania hasła do PiggyApp",
                TextBody = $"Twój kod resetowania hasła to {code}. Kod jest ważny przez {CodeLifetimeMinutes} minut.",
                HtmlBody = $"<p>Twój kod resetowania hasła to <strong>{code}</strong>.</p><p>Kod jest ważny przez {CodeLifetimeMinutes} minut.</p>"
            }, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not deliver the password reset email for user {UserId}", id);
            await RemoveUndeliveredCodeAsync(id, codeId);
            cancellationToken.ThrowIfCancellationRequested();
        }

        return ApplicationResult.Success();
    }

    private async Task<string?> IssueCodeAsync(
        Guid userId, string requestedEmail, Guid codeId, string code, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByEmailAsync(requestedEmail, cancellationToken);
        if (user is not { Status: AccountStatus.Active, DeletedAt: null } || user.Id != userId)
            return null;

        var latestCode = await codesRepository.GetLatestByUserAndTypeAsync(
            userId, VerificationCodeTypeIds.PasswordReset, cancellationToken);
        if (latestCode?.Id == codeId)
            return user.Email;

        var now = dateTimeProvider.UtcNow;
        if (latestCode is not null && latestCode.ExpiresAt > now)
            return null;

        await codesRepository.CreateAsync(new VerificationCode
        {
            Id = codeId,
            UserId = userId,
            TypeId = VerificationCodeTypeIds.PasswordReset,
            CodeHash = codeService.HashCode(userId, code),
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(CodeLifetimeMinutes)
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.Email;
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
            logger.LogError(exception, "Could not clear undelivered password reset code {CodeId}", codeId);
        }
    }
}
