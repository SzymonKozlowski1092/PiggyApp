using PiggyApp.Identity.Domain.Constants;

namespace PiggyApp.Identity.Application.Users.Dtos
{
    public sealed class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public AccountStatus Status { get; set; }
    }
        
}
