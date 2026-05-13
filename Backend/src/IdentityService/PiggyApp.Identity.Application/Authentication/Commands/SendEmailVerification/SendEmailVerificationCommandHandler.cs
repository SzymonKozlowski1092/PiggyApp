using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Services.Abstractions;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendEmailVerification
{
    internal class SendEmailVerificationCommandHandler(
        IEmailSender emailSender,
        IUsersRepository usersRepository,
        IUnitOfWork unitOfWork,
        IVerificationCodesRepository verificationCodesRepository,
        IVerificationCodeService verificationCodeService,
        IDateTimeProvider dateTimeProvider,
        ILogger<SendEmailVerificationCommandHandler> logger) 
        : IRequestHandler<SendEmailVerificationCommand, ApplicationResult<SendEmailVerificationResponseDto>>
    {
        public async Task<ApplicationResult<SendEmailVerificationResponseDto>> Handle(
            SendEmailVerificationCommand request, 
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling sending email verification for email {email}", request.Email);

            var user = await usersRepository.GetByEmailAsync(request.Email, cancellationToken);
            if(user is null)
            {
                logger.LogWarning("No user found with email: {email} to whom the email should be sent.", request.Email);
                return ApplicationResult<SendEmailVerificationResponseDto>.Success(new() 
                { 
                    Message = "If an account with that email exists, a verification email has been sent.",
                });
            }

            if(user.EmailVerifiedAt is not null)
            {
                logger.LogInformation("Email {email} is already verified, no need to send verification email.", request.Email);
                return ApplicationResult<SendEmailVerificationResponseDto>.Success(new()
                {
                    Message = "Email is already verified.",
                });
            }

            var verificationCode = await verificationCodesRepository.GetActiveByUserAndType(user.Id, 1, cancellationToken);
            if(verificationCode is not null)
            {
                logger.LogInformation("A valid verification code already exists for email {email}, no need to send another one.", request.Email);
                return ApplicationResult<SendEmailVerificationResponseDto>.Success(new()
                {
                    Message = "A verification email has already been sent. Please check your inbox or wait a moment to send another message.",
                });
            }

            var code = verificationCodeService.Generate(6);
            var codeHash = verificationCodeService.HashCode(user.Id, code);

            var now = dateTimeProvider.UtcNow;

            await verificationCodesRepository.CreateAsync(new VerificationCode
            {
                UserId = user.Id,
                CodeHash = codeHash,
                TypeId = 1,
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(10),
                AttemptCount = 0
            }, cancellationToken);

            await emailSender.SendAsync(new EmailMessage
            {
                To = request.Email,
                Subject = "Verify your email",
                HtmlBody = $"<h1>Your code is: {code}</h1>",
                TextBody = $"Your code is: {code}"
            }, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Email verification code sent to email: {email}", request.Email);
            return ApplicationResult<SendEmailVerificationResponseDto>.Success(new()
            {
                Message = "If an account with that email exists, a verification email has been sent.",
            });
        }
    }
}
