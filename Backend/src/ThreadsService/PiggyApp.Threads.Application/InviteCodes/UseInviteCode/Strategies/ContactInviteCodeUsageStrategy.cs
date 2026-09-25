using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies
{
    internal sealed class ContactInviteCodeUsageStrategy(
        IUnitOfWork unitOfWork,
        IContactThreadRepository contactThreadRepository,
        IProfileService profileService)
        : InviteCodeUsageStrategy(unitOfWork)
    {
        public override ThreadTypeFilter SupportedThreadType => ThreadTypeFilter.Contact;

        public override async Task<ApplicationResult> UseAsync(
            InviteCode inviteCode,
            Guid profileId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            if (inviteCode.CreatedByProfileId == profileId)
            {
                return ApplicationResult.Failure(
                    new Conflict("User cannot use their own contact invite code."));
            }

            if (inviteCode.CurrencyCode is null)
            {
                return ApplicationResult.Failure(
                    new InternalServerError("Contact invite code has no currency code."));
            }

            var contactExists = await contactThreadRepository.ExistsBetweenProfilesAsync(
                inviteCode.CreatedByProfileId,
                profileId,
                cancellationToken);
            if (contactExists)
            {
                return ApplicationResult.Failure(
                    new Conflict("A contact thread between these users already exists."));
            }

            var creatorProfileResult = await profileService.GetProfileByUserIdAsync(
                inviteCode.CreatedByProfileId.ToString("N"),
                cancellationToken);
            if (creatorProfileResult.IsFailure)
            {
                return ApplicationResult.Failure(creatorProfileResult.Error!);
            }

            var joiningProfileResult = await profileService.GetProfileByUserIdAsync(
                profileId.ToString("N"),
                cancellationToken);
            if (joiningProfileResult.IsFailure)
            {
                return ApplicationResult.Failure(joiningProfileResult.Error!);
            }

            var createContactResult = ContactThread.CreateWithUserMember(
                creatorProfileResult.Data!.Username,
                inviteCode.CreatedByProfileId,
                joiningProfileResult.Data!.Username,
                profileId,
                inviteCode.CurrencyCode.Value,
                now);
            if (createContactResult.IsFailure)
            {
                return createContactResult.ToFailureApplicationResult();
            }

            await contactThreadRepository.CreateAsync(
                createContactResult.Value!,
                cancellationToken);

            return await UseAndPersistAsync(inviteCode, now, cancellationToken);
        }
    }
}
