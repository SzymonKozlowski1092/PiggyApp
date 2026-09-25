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

namespace PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact
{
    internal sealed class CreatePlaceholderContactCommandHandler(
        IContactThreadRepository contactThreadRepository,
        IThreadRepository threadRepository,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        IProfileService profileService,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreatePlaceholderContactCommandHandler> logger)
        : IRequestHandler<CreatePlaceholderContactCommand, ApplicationResult<ThreadDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(CreatePlaceholderContactCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling CreatePlaceholderContactCommand");

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to create placeholder contact");
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(new Unauthorized("User is not authenticated"));
            }
            var creatorProfileId = userContext.UserId.Value;

            var getCreatorProfileResult = await profileService.GetProfileByUserIdAsync(
                creatorProfileId.ToString("N"),
                cancellationToken);
            if (getCreatorProfileResult.IsFailure || getCreatorProfileResult.Data is null)
            {
                logger.LogWarning("Failed to retrieve creator profile for userId: {UserId}", creatorProfileId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(getCreatorProfileResult.Error!);
            }

            var now = dateTimeProvider.UtcNow;

            var createContactResult = ContactThread.CreateWithPlaceholderMember(
                getCreatorProfileResult.Data.Username,
                creatorProfileId,
                request.contactDisplayName,
                request.currencyCode,
                now);
            if (createContactResult.IsFailure)
            {
                logger.LogWarning("Failed to create placeholder contact for userId: {UserId}", creatorProfileId);
                return createContactResult.ToFailureApplicationResult<ThreadDetailsResponseDto>();
            };

            await contactThreadRepository.CreateAsync(createContactResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var thread = await threadRepository.GetByIdWithMembersAsync(
                createContactResult.Value!.Id, 
                cancellationToken) as ContactThread;
            if(thread is null)
            {
                logger.LogError("Thread not found after creation for threadId: {ThreadId}", createContactResult.Value!.Id);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(
                    new InternalServerError("Thread not found after creation"));
            }

            return ApplicationResult<ThreadDetailsResponseDto>.Success(new ThreadDetailsResponseDto(
                thread.Id,
                thread.GetOtherMember(creatorProfileId).Value!.DisplayName.Value,
                thread.CurrencyCode.Value,
                mapper.Map<ThreadTypeResponsePreviewDto>(thread.ThreadType),
                thread.UpdatedAt,
                mapper.Map<List<ThreadMemberResponseDto>>(thread.Members)));
        }
    }
}
