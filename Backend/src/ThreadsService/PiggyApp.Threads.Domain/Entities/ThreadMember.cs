using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public class ThreadMember
    {
        public Guid Id { get; private set; }

        public ThreadMemberDisplayName DisplayName { get; private set; } = null!;
        public DateTimeOffset JoinedAt {  get; private set; }
        public DateTimeOffset? LeftAt {  get; private set; }

        public int RoleId { get; private set; }
        public Guid ThreadId { get; private set; }
        public Guid? ProfileId { get; private set; }
    }
}
