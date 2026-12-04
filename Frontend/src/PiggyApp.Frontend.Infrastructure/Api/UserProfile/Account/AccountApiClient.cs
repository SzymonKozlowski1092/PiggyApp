using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Account;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Account;

internal sealed class AccountApiClient(HttpClient httpClient) : BaseApiClient(httpClient), IAccountApiClient
{
    public Task<ApiResult<AccountResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
        SendAsync<AccountResponseDto>(HttpMethod.Get, $"users/{userId}", queryParams: null, ct);

    public Task<ApiResult> ChangePasswordAsync(ChangePasswordRequestDto request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, "users/change-password", request, ct);

    public Task<ApiResult> SendChangeEmailAsync(SendChangeEmailRequestDto request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, "users/change-email/send", request, ct);

    public Task<ApiResult> ConfirmChangeEmailAsync(ConfirmChangeEmailRequestDto request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, "users/change-email/confirm", request, ct);
}
