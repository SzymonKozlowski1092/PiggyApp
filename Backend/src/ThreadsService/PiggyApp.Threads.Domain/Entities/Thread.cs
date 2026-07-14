using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public abstract class Thread
    {
        private readonly List<ThreadMember> _members = new();

        public Guid Id { get; private set; }

        public CurrencyCode CurrencyCode { get; private set; } = null!;

        public int ThreadTypeId { get; private set; }
        public ThreadType ThreadType { get; private set; } = null!;

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public IReadOnlyCollection<ThreadMember> Members => _members;

        protected Thread() { }

        protected Thread(
            CurrencyCode currencyCode,
            int threadTypeId,
            DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            CurrencyCode = currencyCode;
            ThreadTypeId = threadTypeId;
            CreatedAt = createdAt;
            UpdatedAt = createdAt;
        }

        public bool IsDeleted() => DeletedAt.HasValue;

        public DomainResult<Thread> AddMember(
            string displayName,
            int roleId,
            Guid? profileId = null,
            DateTimeOffset? joinedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var validateMemberResult = ValidateAddingMember(roleId, profileId);
            if (validateMemberResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(validateMemberResult.Error!);
            }

            var createMemberResult = ThreadMember.Create(
                displayName,
                roleId,
                Id,
                profileId,
                joinedAt);
            if (createMemberResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CannotAddMember(createMemberResult.Error!));
            }

            if (profileId.HasValue && _members.Any(member => member.ProfileId == profileId))
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.IsAlreadyMember(profileId.Value, Id));
            }

            _members.Add(createMemberResult.Value!);
            Touch(joinedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> DeleteMember(Guid memberId, DateTimeOffset? removedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var member = _members.FirstOrDefault(item => item.Id == memberId);
            if (member is null)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.MemberNotFound(memberId));
            }

            var validateMemberResult = ValidateDeletingMember(member);
            if (validateMemberResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(validateMemberResult.Error!);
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

        protected abstract DomainResult ValidateAddingMember(int roleId, Guid? profileId);
        protected abstract DomainResult ValidateDeletingMember(ThreadMember member);

        protected DomainResult<Thread> AssignProfileToMember(
            ThreadMember member,
            Guid profileId,
            DateTimeOffset? assignedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            if (_members.Any(existingMember =>
                    existingMember.Id != member.Id &&
                    existingMember.ProfileId == profileId &&
                    existingMember.DeletedAt == null))
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.IsAlreadyMember(profileId, Id));
            }

            var assignProfileResult = member.AssignProfile(profileId);
            if (assignProfileResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CannotAssignProfile(assignProfileResult.Error!));
            }

            Touch(assignedAt);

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

        public DomainResult<Thread> Restore(DateTimeOffset? restoredAt = null)
        {
            if (!IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.NotDeleted());
            }

            var now = restoredAt ?? DateTimeOffset.UtcNow;

            DeletedAt = null;
            UpdatedAt = now;
            Touch(now);

            return DomainResult<Thread>.Success(this);
        }

        protected void Touch(DateTimeOffset? updatedAt = null)
        {
            UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow;
        }
    }
}
