using Grpc.Core;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Models.Profiles;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Infrastructure.Grpc;
using UserProfile.Grpc;

namespace PiggyApp.Shared.Integrations.UserProfileService.Services
{
    internal sealed class ProfileService(
        ProfilesGrpc.ProfilesGrpcClient profilesClient,
        ILogger<ProfileService> logger,
        IUserContext userContext) : IProfileService
    {
        public async Task<ApplicationResult<ProfilePreviewResponse>> GetProfileByUserIdAsync(string userId, CancellationToken ct = default)
        {
            try
            {
                var headers = new Metadata
                {
                    { $"Authorization", $"Bearer {userContext.AccessToken}" }
                };

                var response = await profilesClient.GetProfileByIdAsync(
                new GetProfileByIdRequest { UserId = userId },
                headers: headers,
                cancellationToken: ct);

                if(!Guid.TryParse(response.UserId, out var profileId))
                {
                    return ApplicationResult<ProfilePreviewResponse>.Failure(new InternalServerError("Something went wrong, sorry :("));
                }

                return ApplicationResult<ProfilePreviewResponse>
                    .Success(new ProfilePreviewResponse(profileId, response.Username));
            }
            catch (RpcException rpcEx)
            {
                logger.LogError(
                    "gRPC error while checking if user exists with ID: {UserId} | {Message} |",
                    userId, rpcEx.Message);
                return rpcEx.ToApplicationResult<ProfilePreviewResponse>();
            }
            catch (Exception ex)
            {
                logger.LogError(
                    "An error occurred while checking if user exists with ID: {UserId} | {Message} |",
                    userId, ex.Message);
                return ApplicationResult<ProfilePreviewResponse>.Failure(new InternalServerError("Something went wrong"));
            }
        }
    }
}
