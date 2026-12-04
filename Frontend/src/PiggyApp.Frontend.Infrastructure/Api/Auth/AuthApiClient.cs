using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Contracts.Auth.Responses;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.Auth
{
    internal sealed class AuthApiClient : BaseApiClient, IAuthApiClient
    {
        public AuthApiClient(HttpClient httpClient) : base(httpClient) { }

        public Task<ApiResult<AuthResponse>> LoginAsync(
            LoginRequest loginRequest, 
            CancellationToken ct) =>
                SendAsync<AuthResponse, LoginRequest>(HttpMethod.Post, "auth/login", loginRequest, ct);

        public Task<ApiResult<AuthResponse>> RefreshSessionAsync(
            RefreshSessionRequest request, 
            CancellationToken ct) =>
            SendAsync<AuthResponse, RefreshSessionRequest>(HttpMethod.Post, "auth/refresh-session", request, ct);

        public Task<ApiResult> LogoutAsync(LogoutRequest request, CancellationToken ct) =>
            SendAsync(HttpMethod.Post, "auth/logout", request, ct);

        public Task<ApiResult> LogoutAllDevicesAsync(CancellationToken ct) =>
            SendAsync(HttpMethod.Post, "auth/logout-all-devices", ct);

        public Task<ApiResult> SendPasswordResetAsync(SendPasswordResetRequest request, CancellationToken ct) =>
            SendAsync(HttpMethod.Post, "auth/reset-password/send", request, ct);

        public Task<ApiResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct) =>
            SendAsync(HttpMethod.Post, "auth/reset-password/confirm", request, ct);

        public Task<ApiResult<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct) =>
            SendAsync<RegisterResponse, RegisterRequest>(HttpMethod.Post, "auth/register", request, ct);

        public Task<ApiResult<SendEmailVerifiactionCodeResponse>> SendEmailVerificationCodeAsync(
            SendEmailVerificationCodeRequest request, CancellationToken ct) => 
            SendAsync<SendEmailVerifiactionCodeResponse, SendEmailVerificationCodeRequest>(
                HttpMethod.Post, "auth/email-verification/send", request, ct);

        public Task<ApiResult<ConfirmEmailResponse>> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken ct) =>
            SendAsync<ConfirmEmailResponse, ConfirmEmailRequest>(HttpMethod.Post, "auth/email-verification/confirm", request, ct);
    }
}
