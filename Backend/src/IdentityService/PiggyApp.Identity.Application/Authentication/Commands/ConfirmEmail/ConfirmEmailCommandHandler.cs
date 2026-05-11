using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Application.Authentication.Commands.ConfirmEmail;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Backend.Shared.Results.ApplicationErrors;
using PiggyApp.Backend.Shared.Results.ApplicationErrors.Errors;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Backend.Shared.Results.Application;

internal class ConfirmEmailCommandHandler(
    IUsersRepository userRepository,
    IVerificationCodesRepository codesRepository,
    IUnitOfWork unitOfWork,
    IVerificationCodeService codeService,
    IDateTimeProvider dateTimeProvider,
    ILogger<ConfirmEmailCommandHandler> logger)
    : IRequestHandler<ConfirmEmailCommand, ApplicationResult<ConfirmEmailResponseDto>>
{
    public async Task<ApplicationResult<ConfirmEmailResponseDto>> Handle(
    ConfirmEmailCommand request,
    CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling {CommandName} for email: {Email}", nameof(ConfirmEmailCommand), request.Email);

        cancellationToken.ThrowIfCancellationRequested();

        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            logger.LogWarning("User with email {Email} not found", request.Email);
            return ApplicationResult<ConfirmEmailResponseDto>
                .Failure(new NotFound($"User with email {request.Email} not found"));
        }

        if (user.EmailVerifiedAt is not null)
        {
            return ApplicationResult<ConfirmEmailResponseDto>.Success(new ConfirmEmailResponseDto
            {
                Message = "Email is already verified"
            });
        }

        var code = await codesRepository.GetActiveByUserAndType(user.Id, 1, cancellationToken);
        if (code is null)
        {
            return ApplicationResult<ConfirmEmailResponseDto>
                .Failure(new BadRequest("Active verification code not found"));
        }

        code.AttemptCount++;

        if (!codeService.VerifyCode(user.Id, request.Code, code.CodeHash))
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<ConfirmEmailResponseDto>
                .Failure(new BadRequest("Invalid verification code"));
        }

        var now = dateTimeProvider.UtcNow;

        user.Status = AccountStatus.Active;
        user.EmailVerifiedAt = now;
        user.UpdatedAt = now;

        code.UsedAt = now;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Email for user {Email} successfully verified", request.Email);

        return ApplicationResult<ConfirmEmailResponseDto>.Success(new ConfirmEmailResponseDto
        {
            Message = "Email successfully verified"
        });
    }
}