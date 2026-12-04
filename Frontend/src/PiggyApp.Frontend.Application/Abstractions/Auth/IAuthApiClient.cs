using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Contracts.Auth.Responses;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Auth
{
    public interface IAuthApiClient
    {
        Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default);
        Task<ApiResult<AuthResponse>> RefreshSessionAsync(RefreshSessionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResult> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);
        Task<ApiResult> LogoutAllDevicesAsync(CancellationToken ct = default);
        Task<ApiResult> SendPasswordResetAsync(SendPasswordResetRequest request, CancellationToken ct = default);
        Task<ApiResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
        Task<ApiResult<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
        Task<ApiResult<SendEmailVerifiactionCodeResponse>> SendEmailVerificationCodeAsync(
            SendEmailVerificationCodeRequest request, CancellationToken ct = default);
        Task<ApiResult<ConfirmEmailResponse>> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken ct = default);
    }
}
