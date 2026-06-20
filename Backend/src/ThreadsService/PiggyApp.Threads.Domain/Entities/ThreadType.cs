using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.Entities
{
    public class ThreadType
    {
        public int Id { get; private set; }
        public string Code { get; private set; } = null!;
        public string Name { get; private set; } = null!; //Uniqe
        public int InviteCodeMaxUses { get; private set; }
        public int InviteCodeLifetimeMinutes { get; private set; }

        private ThreadType() { }

        private ThreadType(int id, string code, string name, int inviteCodeMaxUses, int inviteCodeLifetimeMinutes)
        {
            Id = id;
            Code = code;
            Name = name;
            InviteCodeMaxUses = inviteCodeMaxUses;
            InviteCodeLifetimeMinutes = inviteCodeLifetimeMinutes;
        }

        public static DomainResult<ThreadType> Create(
            int id,
            string code,
            string name,
            int inviteCodeMaxUses,
            int inviteCodeLifetimeMinutes)
        {
            if (id < 1)
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.IdIsRequired());
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.CodeIsRequired());
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.NameIsRequired());
            }
            if (inviteCodeMaxUses < 1)
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.InviteCodeMaxUsesIsRequired());
            }
            if (inviteCodeLifetimeMinutes < 1)
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.InviteCodeLifetimeMinutesIsRequired());
            }

            return DomainResult<ThreadType>.Success(
                new ThreadType(id, code, name, inviteCodeMaxUses, inviteCodeLifetimeMinutes));
        }

        public static ThreadType CreateSeed(
            int id,
            string code,
            string name,
            int inviteCodeMaxUses,
            int inviteCodeLifetimeMinutes)
        {
            if (id < 1)
            {
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Code cannot be null or whitespace.", nameof(code));
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }
            if (inviteCodeMaxUses < 1)
            {
                throw new ArgumentException("InviteCodeMaxUses must be greater than 0.", nameof(inviteCodeMaxUses));
            }
            if (inviteCodeLifetimeMinutes < 1)
            {
                throw new ArgumentException("InviteCodeLifetimeMinutes must be greater than 0.", nameof(inviteCodeLifetimeMinutes));
            }

            return new ThreadType(id, code, name, inviteCodeMaxUses, inviteCodeLifetimeMinutes);
        }
    }
}
