using Grpc.Core;
using IdentityService.Grpc;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.UserProfile.Application.Abstractions.Services;

namespace PiggyApp.UserProfile.Infrastructure.Services.GrpcServices
{
    internal class UsersService(
        UsersGrpc.UsersGrpcClient usersClient,
        ILogger<UsersService> logger,
        IUserContext userContext) : IUsersService
    {
        public async Task<ApplicationResult> IsUserExistAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var headers = new Metadata
                {
                    { $"Authorization", $"Bearer {userContext.AccessToken}" }
                };

                var response = await usersClient.GetUserByIdAsync(
                new GetUserByIdRequest { UserId = userId.ToString() },
                headers: headers,
                cancellationToken: cancellationToken);

                if(string.IsNullOrEmpty(response.UserId))
                {
                    return ApplicationResult.Failure(new InternalServerError("User not found"));
                } 

                return ApplicationResult.Success();
            }
            catch (RpcException rpcEx)
            {
                logger.LogError(
                    "gRPC error while checking if user exists with ID: {UserId} | {Message} |",
                    userId, rpcEx.Message);
                return rpcEx.ToApplicationResult();
            }
            catch (Exception ex)
            {
                logger.LogError(
                    "An error occurred while checking if user exists with ID: {UserId} | {Message} |",
                    userId, ex.Message);
                return ApplicationResult.Failure(new InternalServerError("Something went wrong"));
            }
        }
    }
}
