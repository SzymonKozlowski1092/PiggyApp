using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public class Thread
    {
        public Guid Id { get; private set; }
        public ThreadName Name { get; private set; } = null!;

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public CurrencyCode CurrencyCode { get; private set; } = null!;
        public int ThreadTypeId { get; private set; } = 0;
    }
}
