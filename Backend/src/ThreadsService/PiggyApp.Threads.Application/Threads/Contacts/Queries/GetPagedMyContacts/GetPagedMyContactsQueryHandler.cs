using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Contacts.Queries.GetPagedMyContacts
{
    internal sealed class GetPagedMyContactsQueryHandler(
        IContactThreadRepository contactThreadRepository,
        IProfileService profileService,
        IUserContext userContext,
        ILogger<GetPagedMyContactsQueryHandler> logger)
        : IRequestHandler<GetPagedMyContactsQuery, ApplicationResult<PagedResult<ContactThreadResponseDto>>>
    {
        public async Task<ApplicationResult<PagedResult<ContactThreadResponseDto>>> Handle(
            GetPagedMyContactsQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {QueryName}", nameof(GetPagedMyContactsQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                return ApplicationResult<PagedResult<ContactThreadResponseDto>>.Failure(
                    new Unauthorized("User must be authenticated to get contact threads."));
            }

            var userId = userContext.UserId.Value;
            var (contacts, totalCount) = await contactThreadRepository.GetAllUserMatchingAsync(
                userId,
                request.SearchPhrase,
                request.PageSize,
                request.PageNumber,
                request.SortBy,
                request.SortDirection,
                cancellationToken);

            var contactDtoResults = await Task.WhenAll(
                contacts.Select(contact => BuildContactResponseAsync(contact, userId, cancellationToken)));

            var failedResult = contactDtoResults.FirstOrDefault(result => result.IsFailure);
            if (failedResult is not null)
            {
                return ApplicationResult<PagedResult<ContactThreadResponseDto>>.Failure(failedResult.Error!);
            }

            var contactDtos = contactDtoResults.Select(result => result.Data!);
            return ApplicationResult<PagedResult<ContactThreadResponseDto>>.Success(
                new PagedResult<ContactThreadResponseDto>(
                    contactDtos,
                    totalCount,
                    request.PageSize,
                    request.PageNumber));
        }

        private async Task<ApplicationResult<ContactThreadResponseDto>> BuildContactResponseAsync(
            ContactThread contact,
            Guid userId,
            CancellationToken cancellationToken)
        {
            var otherUserIdResult = contact.GetOtherUserId(userId);
            if (otherUserIdResult.IsFailure)
            {
                return otherUserIdResult.ToFailureApplicationResult<ContactThreadResponseDto>();
            }

            var customNameResult = contact.GetCustomNameFor(userId);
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
