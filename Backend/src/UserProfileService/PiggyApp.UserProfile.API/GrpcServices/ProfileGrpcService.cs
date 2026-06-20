using Grpc.Core;
using IdentityService.Grpc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.UserProfile.Application.Profiles.Queries.GetProfileById;
using UserProfile.Grpc;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;

namespace PiggyApp.UserProfile.API.GrpcServices
{
    [Authorize]
    public class ProfileGrpcService(
        IMediator mediator,
        ILogger<ProfileGrpcService> logger) : ProfilesGrpc.ProfilesGrpcBase
    {
        public override async Task<GetProfileByIdResponse> GetProfileById(
            GetProfileByIdRequest request,
            ServerCallContext context)
        {
            logger.LogInformation("Received gRPC request to get profile by user ID: {UserId}", request.UserId);

            if (!Guid.TryParse(request.UserId, out var userId))
            {
                logger.LogInformation("Invalid UserId format provided: {userId}", userId);
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid UserId format."));
            }

            var getProfileResult = await mediator.Send(new GetProfileByIdQuery(userId));
            if (getProfileResult.IsFailure)
            {
                throw getProfileResult.ToRpcException();
            }
            var profile = getProfileResult.Data;
            if(profile is null)
            {
                logger.LogError("Profile query for user ID {UserId} completed successfully but returned null profile.", userId);
                throw new RpcException(new Status(StatusCode.Internal, "Something goes wrong, sorry :("));
            }

            return new GetProfileByIdResponse
            {
                UserId = profile.UserId.ToString("D"),
                Username = profile.Username
            };
        }
    }
}
