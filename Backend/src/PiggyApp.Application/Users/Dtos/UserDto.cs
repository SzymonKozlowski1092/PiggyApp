using PiggyApp.Domain.Constants;

namespace PiggyApp.Application.Users.Dtos
{
    public sealed class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public AccountStatus AccountStatus { get; set; }
    }
        
}
