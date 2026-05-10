using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Application.Common.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.RefreshSessionCommand
{
    public sealed class RefreshSessionCommand(string refreshToken) : IRequest<CommandResult<AuthResponseDto>>
    {
        public string RefreshToken { get; set; } = refreshToken;
    }
}
