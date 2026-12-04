using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;

public interface IAccountApiClient
{
    Task<ApiResult<AccountResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<ApiResult> ChangePasswordAsync(ChangePasswordRequestDto request, CancellationToken ct = default);
    Task<ApiResult> SendChangeEmailAsync(SendChangeEmailRequestDto request, CancellationToken ct = default);
    Task<ApiResult> ConfirmChangeEmailAsync(ConfirmChangeEmailRequestDto request, CancellationToken ct = default);
}
