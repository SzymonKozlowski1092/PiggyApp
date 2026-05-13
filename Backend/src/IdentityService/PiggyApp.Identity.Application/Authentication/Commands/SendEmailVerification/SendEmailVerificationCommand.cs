using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendEmailVerification
{
    public class SendEmailVerificationCommand(string email) : IRequest<ApplicationResult<SendEmailVerificationResponseDto>>
    {
        public string Email { get; set; } = email;
    }
}
