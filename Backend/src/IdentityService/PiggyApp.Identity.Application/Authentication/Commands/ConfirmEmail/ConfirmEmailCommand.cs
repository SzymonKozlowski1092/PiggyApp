using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Application.Common.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<CommandResult<ConfirmEmailResponseDto>>
    {
        public required string Email { get; set; }

        public required string Code { get; set; }
    }
}
