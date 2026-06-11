using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.Entities
{
    public class ThreadType
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!; //Uniqe
        public int InviteCodeMaxUses { get; private set; }

        private ThreadType() { }

        private ThreadType(int id, string name, int inviteCodeMaxUses)
        {
            Id = id;
            Name = name;
            InviteCodeMaxUses = inviteCodeMaxUses;
        }

        public static DomainResult<ThreadType> Create(int id, string name, int inviteCodeMaxUses)
        {
            if (id < 1)
            {
                return DomainResult<ThreadType>
                    .Failure(DomainErrors.ThreadType.IdIsRequired());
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
            
            return DomainResult<ThreadType>.Success(new ThreadType(id, name, inviteCodeMaxUses));
        }

        public static ThreadType CreateSeed(int id, string name, int inviteCodeMaxUses)
        {
            if (id < 1)
            {
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }
            if (inviteCodeMaxUses < 1)
            {
                throw new ArgumentException("InviteCodeMaxUses must be greater than 0.", nameof(inviteCodeMaxUses));
            }
            
            return new ThreadType(id, name, inviteCodeMaxUses);
        }
    }
}
