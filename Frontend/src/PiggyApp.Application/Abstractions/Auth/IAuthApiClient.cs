using PiggyApp.Api.Contracts.Auth.Requests;
using PiggyApp.Api.Contracts.Common.ApiResult;
using PiggyApp.Application.Auth.Dtos.Responses;

namespace PiggyApp.Application.Abstractions.Auth
{
    public interface IAuthApiClient
    {
        Task<ApiResult<AuthResponse>> Login(LoginRequest loginRequest, CancellationToken cancellationToken = default);
        Task<ApiResult<AuthResponse>> RefreshSession(RefreshSessionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResult> Logout(LogoutRequest request, CancellationToken cancellationToken = default);
    }
}
