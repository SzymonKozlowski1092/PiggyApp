using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.Threads.API.Grpc.Mappers;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadById;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadPreviewById;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;
using ThreadsService.Grpc.Models;
using ThreadsService.Grpc.Services;

namespace PiggyApp.Threads.API.Grpc.GrpcServices
{
    [Authorize]
    public sealed class ThreadGrpcService(
        IMediator mediator) : ThreadsGrpc.ThreadsGrpcBase
    {
        public override async Task<ThreadParticipantsResponse> GetThreadParticipants(
            GetThreadByIdRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.ThreadId, out var threadId) || threadId == Guid.Empty)
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument,
                    $"Value of {nameof(request.ThreadId)} was invalid"));

            var result = await mediator.Send(
                new GetThreadParticipantsQuery(threadId), context.CancellationToken);

            return result.IsSuccess
                ? result.Data!.ToGrpc()
                : throw result.ToRpcException();
        }

        public override async Task<ThreadDetailsResponse> GetThreadById(
            GetThreadByIdRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.ThreadId, out var threadId))
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument, 
                    $"Value of {nameof(request.ThreadId)} was invalid"));

            var result = await mediator.Send(new GetThreadByIdQuery(threadId));

            return result.IsSuccess
                ? result.Data!.ToGrpc()
                : throw result.ToRpcException();
        }

        public override async Task<ThreadPreviewResponse> GetThreadPreviewById(
            GetThreadByIdRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.ThreadId, out var threadId))
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument,
                    $"Value of {nameof(request.ThreadId)} was invalid"));

            var result = await mediator.Send(new GetThreadPreviewByIdQuery(threadId));

            return result.IsSuccess
                ? result.Data!.ToGrpc()
                : throw result.ToRpcException();
        }
    }
}
