using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile
{
    public interface IProfileApiClient
    {
        Task<ApiResult<ProfileResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default);

        Task<ApiResult<ProfileResponseDto>> CreateAsync(CreateProfileRequestDto request, CancellationToken ct = default);
        Task<ApiResult<ProfileResponseDto>> ChangeUsernameAsync(ChangeUsernameRequestDto request, CancellationToken ct = default);
    }
}
