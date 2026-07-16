using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies
{
    internal abstract class InviteCodeUsageStrategy(IUnitOfWork unitOfWork)
        : IInviteCodeUsageStrategy
    {
        public abstract ThreadTypeFilter SupportedThreadType { get; }

        public abstract Task<ApplicationResult> UseAsync(
            InviteCode inviteCode,
            Guid profileId,
            DateTimeOffset now,
            CancellationToken cancellationToken);

        protected async Task<ApplicationResult> UseAndPersistAsync(
            InviteCode inviteCode,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            var useResult = inviteCode.Use(now);
            if (useResult.IsFailure)
            {
                return ApplicationResult.Failure(
                    new Gone("Invite code has expired or is no longer active."));
            }

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (PersistenceConcurrencyException)
            {
                return ApplicationResult.Failure(
                    new Conflict("Invite code was changed. Please try again."));
            }
            catch (PersistenceConflictException)
            {
                return ApplicationResult.Failure(
                    new Conflict("The requested thread membership already exists."));
            }

            return ApplicationResult.Success();
        }
    }
}
