using PiggyApp.Identity.Domain.Constants;

namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class Session
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public required string RefreshTokenHash { get; set; }
        
        public ClientType? ClientType { get; set; }
        public Guid DeviceId { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset? RevokedAt { get; set; }
        public DateTimeOffset? LastUsedAt { get; set; }

        public Guid? ReplacedBySessionId { get; set; }

        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
    }
}
