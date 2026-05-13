using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.RegisterUser
{
    public sealed class RegisterUserCommand : IRequest<ApplicationResult<Guid>>
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
