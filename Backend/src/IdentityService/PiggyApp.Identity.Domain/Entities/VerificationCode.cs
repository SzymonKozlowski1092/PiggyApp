namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class VerificationCode
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public required string CodeHash { get; set; }
        public string? TargetEmail { get; set; }
        
        public int TypeId { get; set; }
        public VerificationCodeType Type { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset? UsedAt { get; set; }

        public int AttemptCount { get; set; }
    }
}
