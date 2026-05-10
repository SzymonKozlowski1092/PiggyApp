using PiggyApp.Identity.Domain.Constants;

namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class User
    {
        public Guid Id { get; set; }
        
        public required string Email { get; set; }
        public DateTimeOffset? EmailVerifiedAt { get; set; }

        public required string PasswordHash { get; set; }
        
        public AccountStatus Status { get; set; } = AccountStatus.Inactive;

        public DateTimeOffset? LastLogin { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }

        public Person Person { get; set; } = null!;
        public UserProfile Profile { get; set; } = null!;
        public UserPreferences Preferences { get; set; } = null!;
        public ICollection<Session> Sessions { get; set; } = new List<Session>();

    }
}
