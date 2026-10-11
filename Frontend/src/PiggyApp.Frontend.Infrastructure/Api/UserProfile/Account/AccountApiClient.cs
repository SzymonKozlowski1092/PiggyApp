using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Account;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Account;

internal sealed class AccountApiClient(HttpClient httpClient) : BaseApiClient(httpClient), IAccountApiClient
{
    public Task<ApiResult<AccountResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
        SendAsync<AccountResponseDto>(HttpMethod.Get, $"users/{userId}", queryParams: null, ct);

}
