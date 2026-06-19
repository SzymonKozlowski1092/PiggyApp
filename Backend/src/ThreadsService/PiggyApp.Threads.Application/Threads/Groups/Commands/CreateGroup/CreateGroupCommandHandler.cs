using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup
{
    internal class CreateGroupCommandHandler(
        IGroupThreadRepository groupThreadRepository,
        IThreadTypeRepository threadTypeRepository,
        IUnitOfWork unitOfWork,
        IProfileService profileService,
        IUserContext userContext,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateGroupCommandHandler> logger) : IRequestHandler<CreateGroupCommand, ApplicationResult<GroupThreadPreviewResponseDto>>
    {
        public async Task<ApplicationResult<GroupThreadPreviewResponseDto>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName}", nameof(CreateGroupCommand));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue) 
            {
                logger.LogWarning("Unauthorized attempt to create a group");
                return ApplicationResult<GroupThreadPreviewResponseDto>
                    .Failure(new Unauthorized("You do not have permission to perform this operation."));
            }

            var getCreatorProfileResult = await profileService.GetProfileByUserId(userContext.UserId.Value.ToString("N"), cancellationToken);
            if (getCreatorProfileResult.IsFailure)
            {
                logger.LogWarning(
                    "Failed to retrieve creator profile for user ID {UserId}: {ErrorMessage}",
                    userContext.UserId.Value,
                    getCreatorProfileResult.Error!.Message);

                return ApplicationResult<GroupThreadPreviewResponseDto>
                    .Failure(getCreatorProfileResult.Error!);
            }
            var creatorProfile = getCreatorProfileResult.Data;
            if (creatorProfile is null)
            {
                logger.LogError(
                    "Get creator profile returned success, but returned value was null. Profile id: {profileId}",
                    userContext.UserId);
                return ApplicationResult<GroupThreadPreviewResponseDto>.Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            var threadType = await threadTypeRepository.GetByIdAsync(ThreadTypeConstants.GroupId, cancellationToken);
            if (threadType is null)
            {
                logger.LogError(
                    "Thread type with ID {ThreadTypeId} was not found while creating a group. UserId: {UserId}",
                    ThreadTypeConstants.GroupId,
                    userContext.UserId.Value);

                return ApplicationResult<GroupThreadPreviewResponseDto>
                    .Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            var createThreadResult = GroupThread.Create(
                request.Name,
                request.CurrencyCode,
                request.AvatarUrl,
                dateTimeProvider.UtcNow);
            if(createThreadResult.IsFailure)
            {
                logger.LogWarning("Failed to create thread: {ErrorMessage}", createThreadResult.Error!.Message);
                return createThreadResult.ToFailureApplicationResult<GroupThreadPreviewResponseDto>();
            }
            var thread = createThreadResult.Value;
            if (thread is null)
            {
                logger.LogError(
                    "Group thread creation returned success, but thread value was null. Name: {Name}, CurrencyCode: {CurrencyCode}",
                    request.Name,
                    request.CurrencyCode);
                return ApplicationResult<GroupThreadPreviewResponseDto>.Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            var addOwnerResult = thread.AddMember(
                creatorProfile.Username,
                GroupThreadMemberRoleConstants.OwnerId,
                creatorProfile.UserId,
                dateTimeProvider.UtcNow);
            if (addOwnerResult.IsFailure)
            {
                logger.LogInformation("CODE: {code}, || MESSAGE: {message}", addOwnerResult.Error!.Code, addOwnerResult.Error.Message);
                return ApplicationResult<GroupThreadPreviewResponseDto>.Failure(addOwnerResult.Error.ToApplicationError());
            }

            await groupThreadRepository.CreateAsync(thread, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Group created successfully by user ID {UserId}", 
                creatorProfile.UserId);

            var threadDto = mapper.Map<GroupThreadPreviewResponseDto>(thread);

            return ApplicationResult<GroupThreadPreviewResponseDto>
                .Success(threadDto with { ThreadType = mapper.Map<ThreadTypePreviewDto>(threadType)});
        }
    }
}
