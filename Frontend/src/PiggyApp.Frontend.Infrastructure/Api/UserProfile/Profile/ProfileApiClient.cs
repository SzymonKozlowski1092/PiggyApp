using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Profile
{
    internal sealed class ProfileApiClient : BaseApiClient, IProfileApiClient
    {
        public ProfileApiClient(HttpClient httpClient) : base(httpClient) { }

        public Task<ApiResult<ProfileResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
            SendAsync<ProfileResponseDto>(HttpMethod.Get, $"profiles/{userId}", ct);

        public Task<ApiResult<ProfileResponseDto>> CreateAsync(CreateProfileRequestDto request, CancellationToken ct = default)
            => SendAsync<ProfileResponseDto, CreateProfileRequestDto>(HttpMethod.Post, "profiles", request, ct);

        public Task<ApiResult<ProfileResponseDto>> ChangeUsernameAsync(ChangeUsernameRequestDto request, CancellationToken ct = default)
            => SendAsync<ProfileResponseDto, ChangeUsernameRequestDto>(HttpMethod.Put, "profiles/username", request, ct);
    }
}
