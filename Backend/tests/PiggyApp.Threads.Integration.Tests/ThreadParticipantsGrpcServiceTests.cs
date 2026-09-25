using Grpc.Core;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.API.Grpc.GrpcServices;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using ThreadsService.Grpc.Services;
using Xunit;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadParticipantsGrpcServiceTests
{
    [Theory]
    [InlineData("invalid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task InvalidThreadId_IsRejectedBeforeDispatch(string threadId)
    {
        using var context = new ParticipantsTestContext();
        var service = new ThreadGrpcService(context.Mediator);

        var exception = await Assert.ThrowsAsync<RpcException>(() => service.GetThreadParticipants(
            new GetThreadByIdRequest { ThreadId = threadId }, new TestCallContext(CancellationToken.None)));

        Assert.Equal(StatusCode.InvalidArgument, exception.StatusCode);
        Assert.Equal(0, context.Authorization.Calls);
        Assert.Equal(0, context.Repository.Calls);
    }

    [Theory]
    [InlineData(StatusCode.Unauthenticated)]
    [InlineData(StatusCode.PermissionDenied)]
    [InlineData(StatusCode.NotFound)]
    public async Task ApplicationErrors_PreserveTheirRpcStatus(StatusCode expected)
    {
        using var context = new ParticipantsTestContext();
        if (expected == StatusCode.Unauthenticated)
            context.User.IsAuthenticated = false;
        else if (expected == StatusCode.PermissionDenied)
            context.Authorization.Result = ApplicationResult.Failure(new Forbidden("Not a member"));
        var service = new ThreadGrpcService(context.Mediator);

        var exception = await Assert.ThrowsAsync<RpcException>(() => service.GetThreadParticipants(
            new GetThreadByIdRequest { ThreadId = Guid.NewGuid().ToString() }, new TestCallContext(CancellationToken.None)));

        Assert.Equal(expected, exception.StatusCode);
    }

    [Fact]
    public async Task Participants_MapOptionalProfilesAndHistoricalState_AndForwardCancellation()
    {
        using var context = new ParticipantsTestContext();
        var thread = GroupThread.Create(context.User.UserId!.Value, "Owner", "Trip", "PLN").Value!;
        Assert.True(thread.AddMember("Former", ThreadMemberRoleConstants.MemberId, Guid.NewGuid()).IsSuccess);
        var former = thread.Members.Single(member => member.DisplayName.Value == "Former");
        Assert.True(former.Leave().IsSuccess);
        context.Repository.Thread = thread;
        using var cancellation = new CancellationTokenSource();
        var service = new ThreadGrpcService(context.Mediator);

        var result = await service.GetThreadParticipants(
            new GetThreadByIdRequest { ThreadId = thread.Id.ToString() }, new TestCallContext(cancellation.Token));

        Assert.Equal(thread.Id.ToString("D"), result.ThreadId);
        Assert.Equal("PLN", result.CurrencyCode);
        var owner = result.Members.Single(member => member.DisplayName == "Owner");
        Assert.True(owner.HasProfileId);
        Assert.Equal(context.User.UserId.Value.ToString("D"), owner.ProfileId);
        Assert.True(owner.IsActive);
        var historical = result.Members.Single(member => member.DisplayName == "Former");
        Assert.Equal(former.Id.ToString("D"), historical.ThreadMemberId);
        Assert.False(historical.HasProfileId);
        Assert.False(historical.IsActive);
        Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
        Assert.Equal(cancellation.Token, context.Authorization.CancellationToken);
    }

    private sealed class TestCallContext(CancellationToken cancellationToken) : ServerCallContext
    {
        protected override string MethodCore => "GetThreadParticipants";
        protected override string HostCore => "localhost";
        protected override string PeerCore => "test";
        protected override DateTime DeadlineCore => DateTime.MaxValue;
        protected override Metadata RequestHeadersCore { get; } = new();
        protected override CancellationToken CancellationTokenCore => cancellationToken;
        protected override Metadata ResponseTrailersCore { get; } = new();
        protected override Status StatusCore { get; set; }
        protected override WriteOptions? WriteOptionsCore { get; set; }
        protected override AuthContext AuthContextCore => new("test", new Dictionary<string, List<AuthProperty>>());
        protected override ContextPropagationToken CreatePropagationTokenCore(ContextPropagationOptions? options) => throw new NotSupportedException();
        protected override Task WriteResponseHeadersAsyncCore(Metadata responseHeaders) => Task.CompletedTask;
    }
}
