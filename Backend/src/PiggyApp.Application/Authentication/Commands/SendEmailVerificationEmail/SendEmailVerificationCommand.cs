using MediatR;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.SendEmailVerificationEmail
{
    public class SendEmailVerificationCommand(string email) : IRequest<CommandResult<SendVerificationEmailResultDto>>
    {
        public string Email { get; set; } = email;
    }
}
