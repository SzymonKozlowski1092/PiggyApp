using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class Thread
    {
        private readonly List<ThreadMember> _members = new();

        public Guid Id { get; private set; }
        public ThreadName Name { get; private set; } = null!;

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public CurrencyCode CurrencyCode { get; private set; } = null!;

        public int ThreadTypeId { get; private set; } = 0;
        public ThreadType ThreadType { get; private set; } = null!;

        public IReadOnlyCollection<ThreadMember> Members => _members;

        private Thread() { }

        private Thread(
            ThreadName name,
            CurrencyCode currencyCode,
            int threadTypeId,
            DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            Name = name;
            CurrencyCode = currencyCode;
            ThreadTypeId = threadTypeId;
            CreatedAt = createdAt;
            UpdatedAt = createdAt;
        }

        public static DomainResult<Thread> Create(
            string name,
            string currencyCode,
            int threadTypeId,
            DateTimeOffset? createdAt = null)
        {
            if (threadTypeId < 1)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.ThreadTypeIdRequired());
            }

            var nameResult = ThreadName.Create(name);
            if (nameResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.NameValidationError(nameResult.Error!));
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            return DomainResult<Thread>.Success(
                new Thread(
                    nameResult.Value!,
                    currencyCodeResult.Value!,
                    threadTypeId,
                    createdAt ?? DateTimeOffset.UtcNow));
        }

        public DomainResult<Thread> AddMember(string displayName, int roleId, Guid? profileId = null, DateTimeOffset? joinedAt = null)
        {
            var createMemberResult = ThreadMember.Create(displayName, roleId, this.Id, profileId, joinedAt);
            if (createMemberResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CannotAddMember(createMemberResult.Error!));
            }

            if(profileId.HasValue && _members.Any(m => m.ProfileId == profileId))
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.IsAlreadyMember(profileId.Value, this.Id));
            }

            _members.Add(createMemberResult.Value!);
            Touch(joinedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> DeleteMember(Guid memberId, DateTimeOffset? removedAt = null)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member is null)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.MemberNotFound(memberId));
            }
            
            var deleteMemberResult = member.Delete(removedAt);
            if (deleteMemberResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CannotDeleteMember(deleteMemberResult.Error!));
            }
            
            Touch(removedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> ChangeDisplayName(string name, DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var nameResult = ThreadName.Create(name);
            if (nameResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.NameValidationError(nameResult.Error!));
            }

            Name = nameResult.Value!;
            Touch(updatedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> ChangeCurrencyCode(string currencyCode, DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            CurrencyCode = currencyCodeResult.Value!;
            Touch(updatedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> Delete(DateTimeOffset? deletedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.AlreadyDeleted());
            }

            var now = deletedAt ?? DateTimeOffset.UtcNow;

            DeletedAt = now;
            UpdatedAt = now;

            return DomainResult<Thread>.Success(this);
        }

        public bool IsDeleted() => DeletedAt.HasValue;

        public DomainResult<Thread> Restore(DateTimeOffset? restoredAt = null)
        {
            if (!IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.NotDeleted());
            }

            DeletedAt = null;
            Touch(restoredAt);

            return DomainResult<Thread>.Success(this);
        }

        private void Touch(DateTimeOffset? updatedAt = null)
        {
            UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow;
        }
    }
}
