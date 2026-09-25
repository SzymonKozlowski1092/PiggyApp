using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.API.Extensions;
using PiggyApp.Threads.API.Grpc.GrpcServices;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadById;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadPreviewById;
using ThreadsService.Grpc.Services;
using Xunit;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadGrpcServiceTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ValidThreadId_ReachesApplicationQuery(bool preview)
    {
        var threadId = Guid.NewGuid();
        var handler = new RecordingHandler();
        using var provider = CreateProvider(handler);
        var service = new ThreadGrpcService(new Mediator(provider));
        var request = new GetThreadByIdRequest { ThreadId = threadId.ToString() };

        var exception = await Assert.ThrowsAsync<RpcException>(() => preview
            ? (Task)service.GetThreadPreviewById(request, null!)
            : service.GetThreadById(request, null!));

        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
        Assert.Equal(threadId, handler.ThreadId);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InvalidThreadId_IsRejectedBeforeApplicationQuery(bool preview)
    {
        var handler = new RecordingHandler();
        using var provider = CreateProvider(handler);
        var service = new ThreadGrpcService(new Mediator(provider));
        var request = new GetThreadByIdRequest { ThreadId = "invalid" };

        var exception = await Assert.ThrowsAsync<RpcException>(() => preview
            ? (Task)service.GetThreadPreviewById(request, null!)
            : service.GetThreadById(request, null!));

        Assert.Equal(StatusCode.InvalidArgument, exception.StatusCode);
        Assert.Null(handler.ThreadId);
    }

    [Fact]
    public async Task GrpcRegistration_ExposesThreadAndMembershipMethods()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddGrpc();
        await using var app = builder.Build();

        app.AddGrpc();

        var routes = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .Select(endpoint => endpoint.RoutePattern.RawText)
            .ToList();
        Assert.Contains("/threads.ThreadsGrpc/GetThreadById", routes);
        Assert.Contains("/threads.ThreadsGrpc/GetThreadPreviewById", routes);
        Assert.Contains("/threads.ThreadsGrpc/GetThreadParticipants", routes);
        Assert.Contains("/threads.ThreadMembersGrpc/GetThreadMember", routes);
    }

    private static ServiceProvider CreateProvider(RecordingHandler handler)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssemblyContaining<ThreadGrpcServiceTests>());
        services.AddSingleton<IRequestHandler<GetThreadByIdQuery, ApplicationResult<ThreadDetailsResponseDto>>>(handler);
        services.AddSingleton<IRequestHandler<GetThreadPreviewByIdQuery, ApplicationResult<ThreadPreviewResponseDto>>>(handler);
        return services.BuildServiceProvider();
    }

    private sealed class RecordingHandler :
        IRequestHandler<GetThreadByIdQuery, ApplicationResult<ThreadDetailsResponseDto>>,
        IRequestHandler<GetThreadPreviewByIdQuery, ApplicationResult<ThreadPreviewResponseDto>>
    {
        public Guid? ThreadId { get; private set; }

        public Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(
            GetThreadByIdQuery request, CancellationToken cancellationToken)
        {
            ThreadId = request.ThreadId;
            return Task.FromResult(ApplicationResult<ThreadDetailsResponseDto>.Failure(new NotFound("Thread not found")));
        }

        public Task<ApplicationResult<ThreadPreviewResponseDto>> Handle(
            GetThreadPreviewByIdQuery request, CancellationToken cancellationToken)
        {
            ThreadId = request.ThreadId;
            return Task.FromResult(ApplicationResult<ThreadPreviewResponseDto>.Failure(new NotFound("Thread not found")));
        }
    }
}
