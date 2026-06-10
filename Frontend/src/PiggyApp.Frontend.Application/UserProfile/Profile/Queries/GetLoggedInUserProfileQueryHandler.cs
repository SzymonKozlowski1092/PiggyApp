using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Queries
{
    public sealed class GetLoggedInUserProfileQueryHandler(
        IProfileApiClient profileApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<GetLoggedInUserProfileQuery, Result<ProfileResponseDto>>
    {
        public async Task<Result<ProfileResponseDto>> Handle(GetLoggedInUserProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<ProfileResponseDto>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var result = await profileApiClient.GetByIdAsync(
                userId.Value, 
                cancellationToken);

            if (!result.IsSuccess)
            {
                return Result<ProfileResponseDto>.Failure(
                    result.ToAppError("Nie udało się pobrać profilu użytkownika. Spróbuj ponownie za chwilę."));
            }
            return Result<ProfileResponseDto>.Success(result.Data!);
        }
    }
}
