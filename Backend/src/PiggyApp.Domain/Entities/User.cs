using PiggyApp.Domain.Constants;

namespace PiggyApp.Domain.Entities
{
    public sealed class User
    {
        public Guid Id { get; set; }
        
        public required string Email { get; set; }
        public DateTime? EmailVerifiedAt { get; set; }

        public required string PasswordHash { get; set; }
        
        public AccountStatus Status { get; set; } = AccountStatus.INACTIVE;

        public DateTime? LastLogin { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        public Person Person { get; set; } = null!;
        public UserProfile Profile { get; set; } = null!;
        public UserPreferences Preferences { get; set; } = null!;

    }
}
