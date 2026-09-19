using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember;
using ThreadsService.ThreadMembers.Grpc;

namespace PiggyApp.Threads.API.Grpc.GrpcServices
{
    [Authorize]
    public sealed class ThreadMembersGrpcService(
        IMediator mediator) : ThreadMembersGrpc.ThreadMembersGrpcBase
    {
        public override async Task<GetThreadMemberResponse> GetThreadMember(
            GetThreadMemberRequest request, 
            ServerCallContext context)
        {
            if (!Guid.TryParse(request.ThreadId, out var parsedThreadId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid ThreadId format."));
            if (!Guid.TryParse(request.ProfileId, out var parsedProfileId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid UserId format."));

            var result = await mediator.Send(new GetThreadMemberQuery(parsedThreadId, parsedProfileId));
            if(result.IsFailure)
                throw result.ToRpcException();

            var profileId = result.Data!.ProfileId.HasValue
                ? result.Data.ProfileId.Value.ToString("D") : null;

            return new GetThreadMemberResponse
            {
                Id = result.Data!.Id.ToString("D"),
                DisplayName = result.Data.DisplayName,
                ProfileId = profileId,
                ThreadId = result.Data.ThreadId.ToString("D"),
                Role = result.Data.Role is not null ? new ThreadMemberRoleDto
                {
                    Id = result.Data.Role.Id,
                    Name = result.Data.Role.Name
                } : null
            };
        }
    }
}
