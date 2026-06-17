using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup
{
    internal class CreateGroupCommandHandler(
        IThreadRepository threadRepository,
        IThreadTypeRepository threadTypeRepository,
        IUnitOfWork unitOfWork,
        IProfileService profileService,
        IUserContext userContext,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateGroupCommandHandler> logger) : IRequestHandler<CreateGroupCommand, ApplicationResult<ThreadPreviewResponseDto>>
    {
        public async Task<ApplicationResult<ThreadPreviewResponseDto>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName}", nameof(CreateGroupCommand));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue) 
            {
                logger.LogWarning("Unauthorized attempt to create a group");
                return ApplicationResult<ThreadPreviewResponseDto>
                    .Failure(new Unauthorized("You do not have permission to perform this operation."));
            }

            var getCreatorProfileResult = await profileService.GetProfileByUserId(userContext.UserId.Value.ToString("N"), cancellationToken);
            if (getCreatorProfileResult.IsFailure)
            {
                logger.LogWarning(
                    "Failed to retrieve creator profile for user ID {UserId}: {ErrorMessage}",
                    userContext.UserId.Value,
                    getCreatorProfileResult.Error!.Message);

                return ApplicationResult<ThreadPreviewResponseDto>
                    .Failure(getCreatorProfileResult.Error!);
            }
            var creatorProfile = getCreatorProfileResult.Data;
            if (creatorProfile is null)
            {
                logger.LogError(
                    "Get creator profile returned success, but returned value was null. Profile id: {profileId}",
                    userContext.UserId);
                return ApplicationResult<ThreadPreviewResponseDto>.Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            if (request.ThreadTypeId != ThreadTypeConstants.GroupId)
            {
                logger.LogWarning(
                    "Invalid thread type ID for group creation. Expected ThreadTypeId: {ExpectedThreadTypeId}, Actual ThreadTypeId: {ActualThreadTypeId}, UserId: {UserId}",
                    ThreadTypeConstants.GroupId,
                    request.ThreadTypeId,
                    userContext.UserId.Value);

                return ApplicationResult<ThreadPreviewResponseDto>
                    .Failure(new UnprocessableEntity("Invalid thread type for group creation."));
            }
            var threadType = await threadTypeRepository.GetByIdAsync(request.ThreadTypeId, cancellationToken);
            if (threadType is null)
            {
                logger.LogError(
                    "Thread type with ID {ThreadTypeId} was not found while creating a group. UserId: {UserId}",
                    request.ThreadTypeId,
                    userContext.UserId.Value);

                return ApplicationResult<ThreadPreviewResponseDto>
                    .Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            var createThreadResult = Domain.Entities.Thread.Create(request.Name, request.CurrencyCode, request.ThreadTypeId, dateTimeProvider.UtcNow);
            if(createThreadResult.IsFailure)
            {
                logger.LogWarning("Failed to create thread: {ErrorMessage}", createThreadResult.Error!.Message);
                return createThreadResult.ToFailureApplicationResult<ThreadPreviewResponseDto>();
            }
            var thread = createThreadResult.Value;
            if (thread is null)
            {
                logger.LogError(
                    "Thread creation returned success, but thread value was null. Name: {Name}, CurrencyCode: {CurrencyCode}, ThreadTypeId:{ThreadTypeId}",
                    request.Name,
                    request.CurrencyCode,
                    request.ThreadTypeId);
                return ApplicationResult<ThreadPreviewResponseDto>.Failure(new InternalServerError("An unexpected error occurred while creating the group."));
            }

            await threadRepository.CreateAsync(thread);

            var addOwnerResult = thread.AddMember(
                creatorProfile.Username,
                ThreadMemberRoleConstants.OwnerId,
                creatorProfile.UserId,
                dateTimeProvider.UtcNow);
            if (addOwnerResult.IsFailure)
            {
                logger.LogInformation("CODE: {code}, || MESSAGE: {message}", addOwnerResult.Error!.Code, addOwnerResult.Error.Message);
                return ApplicationResult<ThreadPreviewResponseDto>.Failure(addOwnerResult.Error.ToApplicationError());
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Group created successfully by user ID {UserId}", 
                creatorProfile.UserId);

            var threadDto = mapper.Map<ThreadPreviewResponseDto>(thread);

            return ApplicationResult<ThreadPreviewResponseDto>
                .Success(threadDto with { ThreadType = mapper.Map<ThreadTypePreviewDto>(threadType)});
        }
    }
}
