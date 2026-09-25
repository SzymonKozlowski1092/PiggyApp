extern alias ThreadsIntegration;

using Grpc.Core;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using Xunit;
using ClientModels = ThreadsIntegration::ThreadsService.Grpc.Models;
using ClientServices = ThreadsIntegration::ThreadsService.Grpc.Services;
using ThreadClient = ThreadsIntegration::PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Services.ThreadGrpcClient;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadParticipantsGrpcClientTests
{
    [Fact]
    public async Task ValidResponse_PreservesParticipants_AndForwardsTokenAndCancellation()
    {
        var threadId = Guid.NewGuid();
        var response = CreateResponse(threadId);
        response.Members.Add(new ClientModels.ThreadParticipantResponse
        {
            ThreadMemberId = Guid.NewGuid().ToString(), DisplayName = "Former", IsActive = false
        });
        var transport = new StubClient { Response = response };
        var client = CreateClient(transport);
        using var cancellation = new CancellationTokenSource();

        var result = await client.GetThreadParticipantsAsync(threadId, "access-token", cancellation.Token);

        Assert.True(result.IsSuccess);
        Assert.Equal(threadId, result.Data!.ThreadId);
        Assert.Equal("PLN", result.Data.CurrencyCode);
        Assert.Equal(2, result.Data.Members.Count);
        Assert.Equal(Guid.Parse(response.Members[0].ThreadMemberId), result.Data.Members[0].ThreadMemberId);
        Assert.Equal(Guid.Parse(response.Members[0].ProfileId), result.Data.Members[0].ProfileId);
        Assert.True(result.Data.Members[0].IsActive);
        Assert.Null(result.Data.Members[1].ProfileId);
        Assert.False(result.Data.Members[1].IsActive);
        Assert.Equal(threadId.ToString("D"), transport.Request!.ThreadId);
        Assert.Equal("Bearer access-token", transport.Headers!.Single(header => header.Key == "authorization").Value);
        Assert.Equal(cancellation.Token, transport.CancellationToken);
    }

    [Theory]
    [InlineData("thread-format")]
    [InlineData("thread-empty")]
    [InlineData("thread-mismatch")]
    [InlineData("member-format")]
    [InlineData("member-empty")]
    [InlineData("member-duplicate")]
    [InlineData("profile-format")]
    [InlineData("profile-empty")]
    [InlineData("currency-empty")]
    public async Task InvalidResponse_IsRejectedAsBadGateway(string fault)
    {
        var threadId = Guid.NewGuid();
        var response = CreateResponse(threadId);
        switch (fault)
        {
            case "thread-format": response.ThreadId = "invalid"; break;
            case "thread-empty": response.ThreadId = Guid.Empty.ToString(); break;
            case "thread-mismatch": response.ThreadId = Guid.NewGuid().ToString(); break;
            case "member-format": response.Members[0].ThreadMemberId = "invalid"; break;
            case "member-empty": response.Members[0].ThreadMemberId = Guid.Empty.ToString(); break;
            case "member-duplicate": response.Members.Add(response.Members[0].Clone()); break;
            case "profile-format": response.Members[0].ProfileId = "invalid"; break;
            case "profile-empty": response.Members[0].ProfileId = Guid.Empty.ToString(); break;
            case "currency-empty": response.CurrencyCode = ""; break;
        }

        var result = await CreateClient(new StubClient { Response = response })
            .GetThreadParticipantsAsync(threadId, "token", CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.IsType<BadGateway>(result.Error);
    }

    [Theory]
    [InlineData(StatusCode.Unauthenticated, 401)]
    [InlineData(StatusCode.PermissionDenied, 403)]
    [InlineData(StatusCode.NotFound, 404)]
    [InlineData(StatusCode.Unavailable, 500)]
    public async Task RpcFailure_PreservesMappedErrorAndMessage(StatusCode statusCode, int httpStatus)
    {
        var transport = new StubClient
        {
            ResponseFactory = () => Task.FromException<ClientModels.ThreadParticipantsResponse>(
                new RpcException(new Status(statusCode, "upstream failure")))
        };

        var result = await CreateClient(transport).GetThreadParticipantsAsync(Guid.NewGuid(), "token", CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(httpStatus, result.Error!.Status);
        Assert.Equal("upstream failure", result.Error.Message);
    }

    [Fact]
    public async Task AlreadyCancelledRequest_DoesNotCallTransport()
    {
        var transport = new StubClient();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CreateClient(transport).GetThreadParticipantsAsync(Guid.NewGuid(), "token", cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.Null(transport.Request);
    }

    [Fact]
    public async Task CancelledRpc_PreservesCallerCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var transport = new StubClient
        {
            ResponseFactory = () =>
            {
                cancellation.Cancel();
                return Task.FromException<ClientModels.ThreadParticipantsResponse>(
                    new RpcException(new Status(StatusCode.Cancelled, "cancelled")));
            }
        };

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CreateClient(transport).GetThreadParticipantsAsync(Guid.NewGuid(), "token", cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
    }

    private static ThreadClient CreateClient(StubClient client) => new(client, NullLogger<ThreadClient>.Instance);

    private static ClientModels.ThreadParticipantsResponse CreateResponse(Guid threadId)
    {
        var response = new ClientModels.ThreadParticipantsResponse { ThreadId = threadId.ToString(), CurrencyCode = "PLN" };
        response.Members.Add(new ClientModels.ThreadParticipantResponse
        {
            ThreadMemberId = Guid.NewGuid().ToString(),
            DisplayName = "Owner",
            ProfileId = Guid.NewGuid().ToString(),
            IsActive = true
        });
        return response;
    }

    private sealed class StubClient : ClientServices.ThreadsGrpc.ThreadsGrpcClient
    {
        public ClientModels.ThreadParticipantsResponse Response { get; init; } = new();
        public Func<Task<ClientModels.ThreadParticipantsResponse>>? ResponseFactory { get; init; }
        public ClientServices.GetThreadByIdRequest? Request { get; private set; }
        public Metadata? Headers { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public override AsyncUnaryCall<ClientModels.ThreadParticipantsResponse> GetThreadParticipantsAsync(
            ClientServices.GetThreadByIdRequest request, Metadata? headers = null,
            DateTime? deadline = null, CancellationToken cancellationToken = default)
        {
            Request = request;
            Headers = headers;
            CancellationToken = cancellationToken;
            return new AsyncUnaryCall<ClientModels.ThreadParticipantsResponse>(
                ResponseFactory?.Invoke() ?? Task.FromResult(Response), Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess, () => new Metadata(), () => { });
        }
    }
}
