using MediatR;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Application.Common.Results;
using PiggyApp.Identity.Domain.Constants;

namespace PiggyApp.Identity.Application.Authentication.Commands.Login
{
    public sealed class LoginCommand : IRequest<CommandResult<AuthResponseDto>>
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public Guid DeviceId { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public ClientType? ClientType { get; set; }
    }
}
