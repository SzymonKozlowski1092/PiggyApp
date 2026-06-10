using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public class InviteCode
    {
        public Guid Id { get; private set; }

        public InviteCodeValue Code { get; private set; } = null!;
        public int UsesCount { get; private set; }

        public DateTimeOffset ExpiresAt { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? RevokedAt { get; private set; }

        public int ThreadTypeId { get; private set; }
        public Guid CreatedByProfileId { get; private set; }
        public Guid ThreadId { get; private set; }
    }
}
