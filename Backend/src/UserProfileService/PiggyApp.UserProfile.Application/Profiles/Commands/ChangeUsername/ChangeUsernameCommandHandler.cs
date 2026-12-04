using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.ChangeUsername
{
    internal sealed class ChangeUsernameCommandHandler(
        IUserContext userContext,
        IProfilesRepository profilesRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ILogger<ChangeUsernameCommandHandler> logger) : IRequestHandler<ChangeUsernameCommand, ApplicationResult<ProfileResponseDto>>
    {
        public async Task<ApplicationResult<ProfileResponseDto>> Handle(ChangeUsernameCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || userContext.UserId is not Guid userId)
            {
                logger.LogWarning("Unauthorized attempt to change profile username");
                return ApplicationResult<ProfileResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }

            logger.LogInformation("Handling ChangeUsernameCommand for UserId: {UserId}", userId);

            var profile = await profilesRepository.GetByIdAsync(userId, cancellationToken);
            if (profile is null)
            {
                logger.LogInformation("Profile not found for UserId: {UserId}", userId);
                return ApplicationResult<ProfileResponseDto>.Failure(new NotFound("Profile not found"));
            }

            var changeResult = profile.ChangeUsername(request.Username);
            if (changeResult.IsFailure)
            {
                logger.LogWarning("Failed to change profile username for UserId: {UserId}. Error: {ErrorCode}",
                    userId, changeResult.Error!.Code);
                return changeResult.ToFailureApplicationResult<ProfileResponseDto>();
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<ProfileResponseDto>.Success(mapper.Map<ProfileResponseDto>(profile));
        }
    }
}
