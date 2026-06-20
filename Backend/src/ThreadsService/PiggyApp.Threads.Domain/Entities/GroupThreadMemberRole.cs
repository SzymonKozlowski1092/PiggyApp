using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.Entities
{
    public class GroupThreadMemberRole
    {
        public int Id { get; private set; }
        public string Code { get; private set; } = null!;
        public string Name { get; private set; } = null!; //Uniqe

        private GroupThreadMemberRole() { }

        private GroupThreadMemberRole(int id, string code, string name)
        {
            Id = id;
            Code = code;
            Name = name;
        }

        public static DomainResult<GroupThreadMemberRole> Create(int id, string code, string name)
        {
            if (id < 1)
            {
                return DomainResult<GroupThreadMemberRole>
                    .Failure(DomainErrors.GroupThreadMemberRole.IdIsRequired());
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                return DomainResult<GroupThreadMemberRole>
                    .Failure(DomainErrors.GroupThreadMemberRole.CodeIsRequired());
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                return DomainResult<GroupThreadMemberRole>
                    .Failure(DomainErrors.GroupThreadMemberRole.NameIsRequired());
            }

            return DomainResult<GroupThreadMemberRole>
                .Success(new GroupThreadMemberRole(id, code, name));
        }

        public static GroupThreadMemberRole CreateSeed(int id, string code, string name)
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

            return new GroupThreadMemberRole(id, code, name);
        }
    }
}
