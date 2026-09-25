using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class InviteCode
    {
        public Guid Id { get; private set; }

        public InviteCodeValue Code { get; private set; } = null!;
        public int UsesCount { get; private set; }
        public int MaxUses { get; private set; }

        public DateTimeOffset ExpiresAt { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? RevokedAt { get; private set; }

        public Guid CreatedByProfileId { get; private set; }
        public Guid? ThreadId { get; private set; }
        public CurrencyCode? CurrencyCode { get; private set; }

        public int ThreadTypeId { get; private set; }
        public ThreadType ThreadType { get; private set; } = null!;

        public bool IsRevoked() => RevokedAt.HasValue;
        public bool IsExpired(DateTimeOffset? now = null) => ExpiresAt <= (now ?? DateTimeOffset.UtcNow);
        public bool HasReachedUsageLimit() => UsesCount >= MaxUses;


        private InviteCode() { }

        private InviteCode(
            DateTimeOffset expiresAt,
            DateTimeOffset createdAt,
            int maxUses,
            int threadTypeId,
            Guid createdByProfileId,
            Guid? threadId,
            CurrencyCode? currencyCode)
        {
            Id = Guid.NewGuid();
            Code = InviteCodeValue.Generate();
            ExpiresAt = expiresAt;
            CreatedAt = createdAt;
            MaxUses = maxUses;
            ThreadTypeId = threadTypeId;
            CreatedByProfileId = createdByProfileId;
            ThreadId = threadId;
            CurrencyCode = currencyCode;
        }

        public static DomainResult<InviteCode> CreateForGroup(
            Guid groupThreadId,
            Guid createdByProfileId,
            int maxUses,
            DateTimeOffset expiresAt,
            DateTimeOffset? now = null)
        {
            if (groupThreadId == Guid.Empty)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.ThreadIdRequired());
            }

            return Create(
                groupThreadId,
                ThreadTypeConstants.GroupId,
                createdByProfileId,
                maxUses,
                expiresAt,
                null,
                now);
        }

        public static DomainResult<InviteCode> CreateForContact(
            Guid createdByProfileId,
            string currencyCode,
            int maxUses,
            DateTimeOffset expiresAt,
            DateTimeOffset? now = null)
        {
            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            return Create(
                null,
                ThreadTypeConstants.ContactId,
                createdByProfileId,
                maxUses,
                expiresAt,
                currencyCodeResult.Value,
                now);
        }

        private static DomainResult<InviteCode> Create(
            Guid? threadId,
            int threadTypeId,
            Guid createdByProfileId,
            int maxUses,
            DateTimeOffset expiresAt,
            CurrencyCode? currencyCode,
            DateTimeOffset? now)
        {
            if (createdByProfileId == Guid.Empty)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.CreatedByProfileIdRequired());
            }

            if (maxUses < 1)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.MaxUsesRequired());
            }

            var createdAt = now ?? DateTimeOffset.UtcNow;

            if (expiresAt <= createdAt)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.ExpirationDateMustBeInFuture());
            }   

            return DomainResult<InviteCode>.Success(
                new InviteCode(
                    expiresAt,
                    createdAt,
                    maxUses,
                    threadTypeId,
                    createdByProfileId,
                    threadId,
                    currencyCode));
        }

        public DomainResult<InviteCode> Use(DateTimeOffset? usedAt = null)
        {
            var useTime = usedAt ?? DateTimeOffset.UtcNow;
            if (useTime < CreatedAt)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.UsageAttemptCannotBeBeforeCreatedAt());
            }

            var result = CanBeUsed(useTime);
            if (!result.IsSuccess)
            {
                return DomainResult<InviteCode>.Failure(result.Error!);
            }

            UsesCount++;
            if (HasReachedUsageLimit())
            {
                var revokeResult = Revoke(usedAt);
                if (revokeResult.IsFailure)
                {
                    return DomainResult<InviteCode>.Failure(revokeResult.Error!);
                }
            }

            return DomainResult<InviteCode>.Success(this);
        }

        public DomainResult<InviteCode> Revoke(DateTimeOffset? revokedAt = null)
        {
            if (IsRevoked())
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.AlreadyRevoked());
            }

            var revokeTime = revokedAt ?? DateTimeOffset.UtcNow;
            if (revokeTime < CreatedAt)
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.RevokedAtCannotBeBeforeCreatedAt());
            }

            RevokedAt = revokeTime;

            return DomainResult<InviteCode>.Success(this);
        }

        public DomainResult<InviteCode> CanBeUsed(DateTimeOffset? now = null)
        {
            if (IsRevoked())
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.Revoked());
            }

            if (IsExpired(now))
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.Expired());
            }

            if (HasReachedUsageLimit())
            {
                return DomainResult<InviteCode>.Failure(
                    DomainErrors.InviteCode.MaxUsesReached());
            }

            return DomainResult<InviteCode>.Success(this);
        }
    }
}
