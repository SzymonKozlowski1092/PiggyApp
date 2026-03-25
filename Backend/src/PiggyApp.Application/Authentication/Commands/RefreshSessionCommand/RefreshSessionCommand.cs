using MediatR;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.RefreshSessionCommand
{
    public sealed class RefreshSessionCommand(string refreshToken) : IRequest<CommandResult<AuthResponseDto>>
    {
        public string RefreshToken { get; set; } = refreshToken;
    }
}
