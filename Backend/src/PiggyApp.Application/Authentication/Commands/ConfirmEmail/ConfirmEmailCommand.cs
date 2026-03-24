using MediatR;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<CommandResult<ConfirmEmailResponseDto>>
    {
        public required string Email { get; set; }

        public required string Code { get; set; }
    }
}
