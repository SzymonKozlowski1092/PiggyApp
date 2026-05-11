using MediatR;
using PiggyApp.Backend.Shared.Results.Application;
using PiggyApp.Identity.Application.Authentication.Dtos;

namespace PiggyApp.Identity.Application.Authentication.Commands.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<ApplicationResult<ConfirmEmailResponseDto>>
    {
        public required string Email { get; set; }

        public required string Code { get; set; }
    }
}
