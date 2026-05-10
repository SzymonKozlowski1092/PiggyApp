using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Application.Common.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendEmailVerification
{
    public class SendEmailVerificationCommand(string email) : IRequest<CommandResult<SendEmailVerificationResponseDto>>
    {
        public string Email { get; set; } = email;
    }
}
