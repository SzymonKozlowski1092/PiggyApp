using MediatR;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.SendEmailVerification
{
    public class SendEmailVerificationCommand(string email) : IRequest<CommandResult<SendEmailVerificationResultDto>>
    {
        public string Email { get; set; } = email;
    }
}
