using Grpc.Core;
using IdentityService.Grpc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.Identity.Application.Users.Queries.GetUserById;

namespace PiggyApp.Identity.API.GrpcServices
{
    [Authorize]
    public class UsersGrpcService(IMediator mediator) : UsersGrpc.UsersGrpcBase
    {
        public override async Task<GetUserByIdResponse> GetUserById(
            GetUserByIdRequest request,
            ServerCallContext context)
        {
            if (!Guid.TryParse(request.UserId, out var userId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid UserId format."));
            }

            var result = await mediator.Send(new GetUserByIdQuery(userId), context.CancellationToken);
            if (result.IsFailure) 
            {
                throw result.ToRpcException();
            }

            return new GetUserByIdResponse
            {
                UserId = result.Data!.Id.ToString("D"),
                Email = result.Data!.Email
            };
        }
    }
}
