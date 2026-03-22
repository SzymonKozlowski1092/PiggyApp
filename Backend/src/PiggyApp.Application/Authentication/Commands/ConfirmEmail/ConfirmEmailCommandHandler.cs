using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Abstractions.Security;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;
using PiggyApp.Domain.Constants;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Authentication.Commands.ConfirmEmail
{
    internal class ConfirmEmailCommandHandler(
        IUsersRepository userRepository,
        IVerificationCodesRepository codesRepository,
        IVerificationCodeService codeService,
        ILogger<ConfirmEmailCommandHandler> logger) : IRequestHandler<ConfirmEmailCommand, CommandResult<ConfirmEmailDto>>
    {
        public async Task<CommandResult<ConfirmEmailDto>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName} for email: {Email}", nameof(ConfirmEmailCommand), request.Email);

            var user = await userRepository.GetByEmailAsync(request.Email);
            if (user is null) 
            {
                logger.LogWarning("User with email {Email} not found", request.Email);
                return CommandResult<ConfirmEmailDto>.Failure("User not found", ErrorType.BadRequest);
            }

            if(user.EmailVerifiedAt is not null)
            {
                logger.LogInformation("Email for user {Email} is already verified", request.Email);
                return CommandResult<ConfirmEmailDto>.Success(new ConfirmEmailDto 
                {
                    Success = true,
                    Message = "Email is already verified"
                });
            }

            var code = await codesRepository.GetActiveByUserAndType(user.Id, 1);
            if(code is null)
            {
                logger.LogWarning("Not found active verification code for user {Email}", request.Email);
                return CommandResult<ConfirmEmailDto>.Failure("Not found active verification code", ErrorType.BadRequest);
            }

            code.AttemptCount++;
            if (!codeService.VerifyCode(user.Id, request.Code, code.CodeHash))
            {
                logger.LogWarning("Invalid verification code for user {Email}", request.Email);

                await codesRepository.SaveChangesAsync();                
                return CommandResult<ConfirmEmailDto>.Failure("Invalid verification code", ErrorType.BadRequest);
            }

            user.Status = AccountStatus.Active;
            user.EmailVerifiedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            code.UsedAt = DateTime.UtcNow;
            
            await userRepository.SaveChangesAsync();    

            logger.LogInformation("Email for user {Email} successfully verified", request.Email);
            return CommandResult<ConfirmEmailDto>.Success(new ConfirmEmailDto 
            {
                Success = true,
                Message = "Email successfully verified"
            });
        }
    }
}
