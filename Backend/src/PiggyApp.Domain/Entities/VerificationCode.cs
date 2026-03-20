namespace PiggyApp.Domain.Entities
{
    public sealed class VerificationCode
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public required string Code { get; set; }
        
        public int TypeId { get; set; }
        public VerificationCodeType Type { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }

        public int AttemptCount { get; set; } = 0;
    }
}
