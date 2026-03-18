using PiggyApp.Domain.Constants;

namespace PiggyApp.Domain.Entities
{
    public sealed class Sessions
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public required string RefreshToken { get; set; }
        
        public ClientType? ClientType { get; set; }
        public Guid DeviceId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime? LastUsedAt { get; set; }

        public Guid? ReplacedBySessionId { get; set; }

        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
    }
}
