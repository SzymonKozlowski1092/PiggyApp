using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Account;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Account;

internal sealed class UserPreferencesApiClient(HttpClient httpClient) : BaseApiClient(httpClient), IUserPreferencesApiClient
{
    public Task<ApiResult<UserPreferencesResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
        SendAsync<UserPreferencesResponseDto>(HttpMethod.Get, $"user-preferences/{userId}", queryParams: null, ct);

    public Task<ApiResult<UserPreferencesResponseDto>> CreateAsync(CreateUserPreferencesRequestDto request, CancellationToken ct = default) =>
        SendAsync<UserPreferencesResponseDto, CreateUserPreferencesRequestDto>(HttpMethod.Post, "user-preferences", request, ct);
}
