using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.Threads.API.Grpc.Mappers;
using PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember;
using ThreadsService.Grpc.Models;
using ThreadsService.Grpc.Services;

namespace PiggyApp.Threads.API.Grpc.GrpcServices
{
    [Authorize]
    public sealed class ThreadMembersGrpcService(
        IMediator mediator) : ThreadMembersGrpc.ThreadMembersGrpcBase
    {
        public override async Task<ThreadMemberResponse> GetThreadMember(
            GetThreadMemberRequest request, 
            ServerCallContext context)
        {
            if (!Guid.TryParse(request.ThreadId, out var parsedThreadId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid ThreadId format."));
            if (!Guid.TryParse(request.ProfileId, out var parsedProfileId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid UserId format."));

            var result = await mediator.Send(
                new GetThreadMemberQuery(parsedThreadId, parsedProfileId));

            return result.IsSuccess 
                ? result.Data!.ToGrpc() 
                : throw result.ToRpcException();
        }
    }
}
