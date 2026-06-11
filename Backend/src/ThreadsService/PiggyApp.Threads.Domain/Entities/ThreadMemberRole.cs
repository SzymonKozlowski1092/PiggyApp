using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.Entities
{
    public class ThreadMemberRole
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!; //Uniqe

        private ThreadMemberRole() { }

        private ThreadMemberRole(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public static DomainResult<ThreadMemberRole> Create(int id, string name)
        {
            if (id < 1)
            {
                return DomainResult<ThreadMemberRole>
                    .Failure(DomainErrors.ThreadMemberRole.IdIsRequired());
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                return DomainResult<ThreadMemberRole>
                    .Failure(DomainErrors.ThreadMemberRole.NameIsRequired());
            }

            return DomainResult<ThreadMemberRole>
                .Success(new ThreadMemberRole(id, name));
        }

        public static ThreadMemberRole CreateSeed(int id, string name)
        {
            if (id < 1)
            {
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
            }
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }

            return new ThreadMemberRole(id, name);
        }
    }
}
