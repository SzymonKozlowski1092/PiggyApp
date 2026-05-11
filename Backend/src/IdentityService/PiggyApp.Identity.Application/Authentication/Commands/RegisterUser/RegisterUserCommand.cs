using MediatR;
using PiggyApp.Backend.Shared.Results.Application;

namespace PiggyApp.Identity.Application.Authentication.Commands.RegisterUser
{
    public sealed class RegisterUserCommand : IRequest<ApplicationResult<Guid>>
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public required string Username { get; set; } 
        public string? AvatarUrl { get; set; }
        public int CurrencyId { get; set; }
        public int LanguageId { get; set; }
    }
}
