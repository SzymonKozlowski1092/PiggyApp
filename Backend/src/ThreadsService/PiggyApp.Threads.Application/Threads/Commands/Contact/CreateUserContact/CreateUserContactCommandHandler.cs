using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Commands.Contact.CreateUserContact
{
    internal sealed class CreateUserContactCommandHandler(
        IContactThreadRepository contactThreadRepository,
        IThreadRepository threadRepository,
        IUnitOfWork unitOfWork,
        IProfileService profileService,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<CreateUserContactCommandHandler> logger) 
        : IRequestHandler<CreateUserContactCommand, ApplicationResult<ThreadDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(CreateUserContactCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling CreateUserContactCommand");

            if(!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Attempted to create contact without authentication");
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(new Unauthorized("User is not authenticated"));
            }
            var creatorId = userContext.UserId.Value;

            logger.LogInformation(
                    "Creating contact with profile ID: {ProfileId}",
                    request.ContactProfileId);

            var now = dateTimeProvider.UtcNow;

            var getCreatorProfileResult = await profileService.GetProfileByUserIdAsync(
                creatorId.ToString("N"),
                cancellationToken);
            if (getCreatorProfileResult.IsFailure)
            {
                logger.LogError(
                    "Failed to retrieve creator profile for user ID: {UserId}",
                    creatorId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(getCreatorProfileResult.Error!);
            }

            var getContactProfileResult = await profileService.GetProfileByUserIdAsync(
                request.ContactProfileId.ToString("N"),
                cancellationToken);
            if (getContactProfileResult.IsFailure)
            {
                logger.LogError(
                    "Failed to retrieve contact profile for profile ID: {ProfileId}",
                    request.ContactProfileId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(getContactProfileResult.Error!);
            }

            var createContactResult = ContactThread.CreateWithUserMember(
                getCreatorProfileResult.Data!.Username,
                creatorId,
                getContactProfileResult.Data!.Username,
                request.ContactProfileId,
                request.CurrencyCode,
                now);
            if (createContactResult.IsFailure)
            {
                logger.LogInformation(
                    "Failed to create contact thread for creator profile ID: {CreatorProfileId} and contact profile ID: {ContactProfileId}",
                    creatorId,
                    request.ContactProfileId);
                return createContactResult.ToFailureApplicationResult<ThreadDetailsResponseDto>();
            }
            var contact = createContactResult.Value!;

            await contactThreadRepository.CreateAsync(contact, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var createdContact = await threadRepository.GetByIdWithMembersAsync(
                contact.Id, 
                cancellationToken) as ContactThread;

            return ApplicationResult<ThreadDetailsResponseDto>.Success(new ThreadDetailsResponseDto(
                createdContact!.Id,
                createdContact.GetOtherMember(creatorId).Value!.DisplayName.Value,
                createdContact.CurrencyCode.Value,
                mapper.Map<ThreadTypeResponsePreviewDto>(createdContact.ThreadType),
                createdContact.UpdatedAt,
                mapper.Map<List<ThreadMemberResponseDto>>(createdContact.Members)));
        }
    }
}
