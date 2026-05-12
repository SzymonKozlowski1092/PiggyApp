using PiggyApp.Identity.Domain.Constants;

namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class User
    {
        public Guid Id { get; set; }
        
        public string Email { get; set; } = string.Empty;
        public DateTimeOffset? EmailVerifiedAt { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public AccountStatus Status { get; set; } = AccountStatus.Inactive;

        public DateTimeOffset? LastLogin { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();

    }
}
