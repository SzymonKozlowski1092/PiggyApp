using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Abstractions.Email;
using PiggyApp.Application.Abstractions.Security;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Authentication.Commands.SendEmailVerificationEmail
{
    internal class SendEmailVerificationCommandHandler(
        IEmailSender emailSender,
        IUsersRepository usersRepository,
        IVerificationCodesRepository verificationCodesRepository,
        IVerificationCodeService verificationCodeService,
        ILogger<SendEmailVerificationCommandHandler> logger) 
        : IRequestHandler<SendEmailVerificationCommand, CommandResult<SendVerificationEmailResultDto>>
    {
        public async Task<CommandResult<SendVerificationEmailResultDto>> Handle(
            SendEmailVerificationCommand request, 
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling sending email verification for email {email}", request.Email);

            var user = await usersRepository.GetByEmailAsync(request.Email);
            if(user is null)
            {
                logger.LogWarning("No user found with email: {email} to whom the email should be sent.", request.Email);
                return CommandResult<SendVerificationEmailResultDto>.Success(new() 
                { 
                    Message = "If an account with that email exists, a verification email has been sent.",
                });
            }

            if(user.EmailVerifiedAt is not null)
            {
                logger.LogInformation("Email {email} is already verified, no need to send verification email.", request.Email);
                return CommandResult<SendVerificationEmailResultDto>.Success(new()
                {
                    Message = "Email is already verified.",
                });
            }

            var verificationCode = await verificationCodesRepository.GetByUserAndType(user.Id, 1);
            if(verificationCode is not null && verificationCode.ExpiresAt > DateTime.UtcNow)
            {
                logger.LogInformation("A valid verification code already exists for email {email}, no need to send another one.", request.Email);
                return CommandResult<SendVerificationEmailResultDto>.Success(new()
                {
                    Message = "A verification email has already been sent. Please check your inbox or wait a moment to send another message.",
                });
            }

            var code = verificationCodeService.Generate(6);
            var codeHash = verificationCodeService.HashCode(user.Id, code);
            await verificationCodesRepository.CreateAsync(new VerificationCode
            {

                UserId = user.Id,
                CodeHash = codeHash,
                TypeId = 1,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                AttemptCount = 0
            });

            await emailSender.SendAsync(new EmailMessage
            {
                To = request.Email,
                Subject = "Verify your email",
                HtmlBody = $"<h1>Your code is: {code}</h1>",
                TextBody = $"Your code is: {code}"
            }, cancellationToken);

            await verificationCodesRepository.SaveChangesAsync();

            logger.LogInformation("Email verification code sent to email: {email}", request.Email);
            return CommandResult<SendVerificationEmailResultDto>.Success(new()
            {
                Message = "If an account with that email exists, a verification email has been sent.",
            });
        }
    }
}
