using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.CreateProfile
{
    internal sealed class CreateProfileCommandHandler(
        IProfilesRepository profileRepository,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        IUsersService usersService,
        AutoMapper.IMapper mapper,
        ILogger<CreateProfileCommandHandler> logger) : IRequestHandler<CreateProfileCommand, ApplicationResult<ProfileResponseDto>>
    {
        public async Task<ApplicationResult<ProfileResponseDto>> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling CreateProfileCommand for user {UserId}.", request.UserId);

            if (!userContext.IsAuthenticated)
            {
                logger.LogWarning("Unauthorized attempt to create a profile for user {UserId}.", userContext.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(new Unauthorized("User is not authenticated"));
            }

            var userExists = await usersService.IsUserExistAsync(request.UserId, cancellationToken);
            if(userExists.IsFailure)
            {
                logger.LogWarning("Attempt to create a profile for non-existent user {UserId}.", request.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(new UnprocessableEntity($"User with id {request.UserId} does not exist"));
            }

            if (request.UserId != userContext.UserId)
            {
                logger.LogWarning("User {UserId} attempted to create a profile for another user {TargetUserId}.", userContext.UserId, request.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(new Forbidden("Cannot create a profile for another user"));
            }

            if(await profileRepository.ExistsByIdAsync(request.UserId, cancellationToken)) {
                logger.LogWarning("Profiles for user {UserId} already exists", request.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(
                    new Conflict($"Profiles for user {request.UserId} already exists"));
            }

            var createProfileResult = Profile.Create(request.UserId, request.Username, request.AvatarUrl);
            if (createProfileResult.IsFailure)
            {
                logger.LogWarning(
                    "|Failed to create profile for user {userId}| Code {code} | Message {message} |",
                    request.UserId,
                    createProfileResult.Error!.Code,
                    createProfileResult.Error!.Message);
                return createProfileResult.ToFailureApplicationResult<ProfileResponseDto>();
            }

            await profileRepository.CreateAsync(createProfileResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<ProfileResponseDto>
                .Success(mapper.Map<ProfileResponseDto>(createProfileResult.Value));
        }
    }
}
