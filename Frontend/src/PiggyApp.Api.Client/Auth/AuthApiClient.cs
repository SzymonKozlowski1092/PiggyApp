using PiggyApp.Api.Client.Common;
using PiggyApp.Api.Contracts.Auth.Requests;
using PiggyApp.Api.Contracts.Common.ApiResult;
using PiggyApp.Application.Abstractions.Auth;
using PiggyApp.Application.Auth.Dtos.Responses;

namespace PiggyApp.Api.Client.Auth
{
    internal sealed class AuthApiClient : BaseApiClient, IAuthApiClient
    {
        public AuthApiClient(HttpClient httpClient) : base(httpClient)
        {
        }

        public Task<ApiResult<AuthResponse>> Login(
            LoginRequest loginRequest, 
            CancellationToken ct) =>
                SendAsync<AuthResponse, LoginRequest>(HttpMethod.Post, "auth/login", loginRequest, ct);

        public Task<ApiResult<AuthResponse>> RefreshSession(
            RefreshSessionRequest request, 
            CancellationToken ct) =>
            SendAsync<AuthResponse, RefreshSessionRequest>(HttpMethod.Post, "auth/refresh-session", request, ct);

        public Task<ApiResult> Logout(LogoutRequest request, CancellationToken ct) =>
            SendAsync(HttpMethod.Post, "auth/logout", request);
    }
}
