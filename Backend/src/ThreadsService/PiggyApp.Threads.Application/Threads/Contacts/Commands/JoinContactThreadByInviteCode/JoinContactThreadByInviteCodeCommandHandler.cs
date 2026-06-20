using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.JoinContactThreadByInviteCode
{
    internal sealed class JoinContactThreadByInviteCodeCommandHandler(
        IInviteCodeRepository inviteCodeRepository,
        IContactThreadRepository contactThreadRepository,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IProfileService profileService,
        IDateTimeProvider dateTimeProvider,
        ILogger<JoinContactThreadByInviteCodeCommandHandler> logger) : IRequestHandler<JoinContactThreadByInviteCodeCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(
            JoinContactThreadByInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                return ApplicationResult.Failure(
                    new Unauthorized("User must be authenticated to join a contact thread."));
            }

            var profileResult = await profileService.GetProfileByUserId(
                userContext.UserId.Value.ToString("N"),
                cancellationToken);
            if (profileResult.IsFailure)
            {
                return ApplicationResult.Failure(profileResult.Error!);
            }

            var codeResult = InviteCodeValue.Create(request.InviteCode);
            if (codeResult.IsFailure)
            {
                return codeResult.ToFailureApplicationResult();
            }

            var inviteCode = await inviteCodeRepository.GetByCodeAsync(codeResult.Value!, cancellationToken);
            if (inviteCode is null)
            {
                return ApplicationResult.Failure(new NotFound($"Invite code '{request.InviteCode}' was not found."));
            }

            if (inviteCode.ThreadTypeId != ThreadTypeConstants.ContactId)
            {
                return ApplicationResult.Failure(new UnprocessableEntity("Invite code is not a contact invite code."));
            }

            var canBeUsedResult = inviteCode.CanBeUsed(dateTimeProvider.UtcNow);
            if (canBeUsedResult.IsFailure)
            {
                return ApplicationResult.Failure(new Gone("Invite code has expired or is no longer active."));
            }

            if (inviteCode.CurrencyCode is null)
            {
                logger.LogError("Contact invite code {Code} has no currency code", inviteCode.Code.Value);
                return ApplicationResult.Failure(new InternalServerError("Contact invite code has no currency code."));
            }

            var existingContact = await contactThreadRepository.GetByUsersAsync(
                inviteCode.CreatedByProfileId,
                userContext.UserId.Value,
                cancellationToken);
            if (existingContact is not null)
            {
                return ApplicationResult.Failure(new Conflict("A contact thread between these users already exists."));
            }

            var createContactResult = ContactThread.Create(
                inviteCode.CreatedByProfileId,
                userContext.UserId.Value,
                inviteCode.CurrencyCode.Value,
                dateTimeProvider.UtcNow);
            if (createContactResult.IsFailure)
            {
                return createContactResult.ToFailureApplicationResult();
            }

            var useResult = inviteCode.Use(dateTimeProvider.UtcNow);
            if (useResult.IsFailure)
            {
                return useResult.ToFailureApplicationResult();
            }

            await contactThreadRepository.CreateAsync(createContactResult.Value!, cancellationToken);

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (PersistenceConcurrencyException)
            {
                return ApplicationResult.Failure(new Gone("Invite code has already been used."));
            }

            return ApplicationResult.Success();
        }
    }
}
