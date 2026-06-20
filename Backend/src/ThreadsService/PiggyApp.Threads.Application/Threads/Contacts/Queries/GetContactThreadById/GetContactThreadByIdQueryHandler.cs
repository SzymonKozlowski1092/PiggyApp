using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Contacts.Queries.GetContactThreadById
{
    internal sealed class GetContactThreadByIdQueryHandler(
        IContactThreadRepository contactThreadRepository,
        IProfileService profileService,
        IUserContext userContext,
        ILogger<GetContactThreadByIdQueryHandler> logger) : IRequestHandler<GetContactThreadByIdQuery, ApplicationResult<ContactThreadResponseDto>>
    {
        public async Task<ApplicationResult<ContactThreadResponseDto>> Handle(
            GetContactThreadByIdQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {QueryName}", nameof(GetContactThreadByIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                return ApplicationResult<ContactThreadResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to get a contact thread."));
            }

            var contact = await contactThreadRepository.GetByIdAsync(request.ContactThreadId, cancellationToken);
            if (contact is null)
            {
                return ApplicationResult<ContactThreadResponseDto>.Failure(
                    new NotFound($"Contact thread with ID {request.ContactThreadId} was not found."));
            }

            var otherUserIdResult = contact.GetOtherUserId(userContext.UserId.Value);
            if (otherUserIdResult.IsFailure)
            {
                return otherUserIdResult.ToFailureApplicationResult<ContactThreadResponseDto>();
            }

            var customNameResult = contact.GetCustomNameFor(userContext.UserId.Value);
            if (customNameResult.IsFailure)
            {
                return customNameResult.ToFailureApplicationResult<ContactThreadResponseDto>();
            }
            var customName = customNameResult.Value;

            var displayName = customName?.Value;
            if (displayName is null)
            {
                var profileResult = await profileService.GetProfileByUserId(
                    otherUserIdResult.Value.ToString("N"),
                    cancellationToken);
                if (profileResult.IsFailure)
                {
                    logger.LogWarning(
                        "Failed to fetch the profile of contact user {ContactUserId}",
                        otherUserIdResult.Value);
                    return ApplicationResult<ContactThreadResponseDto>.Failure(profileResult.Error!);
                }

                displayName = profileResult.Data!.Username;
            }

            return ApplicationResult<ContactThreadResponseDto>.Success(
                new ContactThreadResponseDto(
                    contact.Id,
                    otherUserIdResult.Value,
                    displayName,
                    customName is not null,
                    contact.CurrencyCode.Value));
        }
    }
}
