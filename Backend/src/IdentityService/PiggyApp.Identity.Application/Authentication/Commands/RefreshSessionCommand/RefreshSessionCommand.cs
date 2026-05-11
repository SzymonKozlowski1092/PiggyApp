using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Backend.Shared.Results.Application;

namespace PiggyApp.Identity.Application.Authentication.Commands.RefreshSessionCommand
{
    public sealed class RefreshSessionCommand(string refreshToken) : IRequest<ApplicationResult<AuthResponseDto>>
    {
        public string RefreshToken { get; set; } = refreshToken;
    }
}
