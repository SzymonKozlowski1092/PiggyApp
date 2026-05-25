using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Profiles.Queries.GetProfileById
{
    internal sealed class GetProfileByIdQueryHandler(
        IProfilesRepository profilesRepository,
        IUserContext userContext,
        AutoMapper.IMapper mapper,
        ILogger<GetProfileByIdQueryHandler> logger) : IRequestHandler<GetProfileByIdQuery, ApplicationResult<ProfileResponseDto>>
    {
        public async Task<ApplicationResult<ProfileResponseDto>> Handle(GetProfileByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {RequestName} for UserId: {UserId}", nameof(GetProfileByIdQuery), request.UserId);

            if (!userContext.IsAuthenticated) 
            {
                logger.LogWarning("Unauthorized access attempt to {RequestName} for UserId: {UserId}", nameof(GetProfileByIdQuery), request.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(new Unauthorized("User must be authenticated to access this resource"));
            }
            
            var profile = await profilesRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (profile is null) 
            {
                logger.LogInformation("Profile not found for UserId: {UserId}", request.UserId);
                return ApplicationResult<ProfileResponseDto>.Failure(new NotFound("Profile not found"));
            }

            return ApplicationResult<ProfileResponseDto>.Success(mapper.Map<ProfileResponseDto>(profile));
        }
    }
}
