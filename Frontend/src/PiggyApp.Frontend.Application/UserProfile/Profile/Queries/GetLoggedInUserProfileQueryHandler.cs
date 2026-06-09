using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Queries
{
    public sealed class GetLoggedInUserProfileQueryHandler(
        IProfileApiClient profileApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<GetLoggedInUserProfileQuery, Result<ProfileResponseDto>>
    {
        public async Task<Result<ProfileResponseDto>> Handle(GetLoggedInUserProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await profileApiClient.GetByIdAsync(
                (await secureStorageService.GetUserIdAsync()).Value, 
                cancellationToken);

            if (!result.IsSuccess)
            {
                var error = result.ErrorResponse;
                if (error is null)
                {
                    return Result<ProfileResponseDto>.Failure(new AppError(-1, "An unknown error occurred."));
                }

                return Result<ProfileResponseDto>.Failure(new AppError(
                    error.Status ?? -1, 
                    error.Detail ?? "An error occurred."));
            }
            return Result<ProfileResponseDto>.Success(result.Data!);
        }
    }
}
