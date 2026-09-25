using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;

public interface IUserPreferencesApiClient
{
    Task<ApiResult<UserPreferencesResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<ApiResult<UserPreferencesResponseDto>> CreateAsync(CreateUserPreferencesRequestDto request, CancellationToken ct = default);
}
