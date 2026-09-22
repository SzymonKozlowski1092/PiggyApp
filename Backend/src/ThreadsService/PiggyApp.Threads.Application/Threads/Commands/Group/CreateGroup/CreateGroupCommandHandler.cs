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

namespace PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup
{
    internal sealed class CreateGroupCommandHandler(
        IGroupThreadRepository groupRepository,
        IProfileService profileService,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateGroupCommandHandler> logger) 
        : IRequestHandler<CreateGroupCommand, ApplicationResult<ThreadDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Creating group thread with Name: {Name} and currency code: {CurrencyCode}", request.Name, request.CurrencyCode);

            if(!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Attempted to create group thread without authentication.");
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }
            var creatorId = userContext.UserId.Value;

            var getCreatorProfileResult = await profileService.GetProfileByUserIdAsync(
                creatorId.ToString("N"), 
                cancellationToken);
            if(getCreatorProfileResult.IsFailure || getCreatorProfileResult.Data is null)
            {
                logger.LogWarning(
                    "Failed to retrieve profile for user ID: {UserId}. Error: {Error}", 
                    creatorId, getCreatorProfileResult.Error?.Message);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(getCreatorProfileResult.Error!);
            }

            var createGroupResult = GroupThread.Create(
                creatorId,
                getCreatorProfileResult.Data.Username,
                request.Name,
                request.CurrencyCode, 
                createdAt: dateTimeProvider.UtcNow);
            if (createGroupResult.IsFailure)
            {
                logger.LogWarning(
                    "Failed to create group thread. Error: {Error}",
                    createGroupResult.Error?.Message);
                return createGroupResult.ToFailureApplicationResult<ThreadDetailsResponseDto>();
            }

            await groupRepository.CreateAsync(createGroupResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var group = await groupRepository.GetByIdWithMembersAsync(createGroupResult.Value!.Id, cancellationToken);
            if (group is null)
            {
                logger.LogError(
                    "Group thread created but could not be retrieved. Thread ID: {ThreadId}",
                    createGroupResult.Value!.Id);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(new InternalServerError("Group thread could not be found after creation."));
            }

            return ApplicationResult<ThreadDetailsResponseDto>.Success(new ThreadDetailsResponseDto(
                group.Id,
                group.Name.Value,
                group.CurrencyCode.Value,
                mapper.Map<ThreadTypeResponsePreviewDto>(group.ThreadType),
                group.UpdatedAt,
                mapper.Map<List<ThreadMemberResponseDto>>(group.Members)));
        }
    }
}
