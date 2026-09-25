extern alias ThreadsIntegration;

using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using Xunit;
using ClientModels = ThreadsIntegration::ThreadsService.Grpc.Models;
using ClientServices = ThreadsIntegration::ThreadsService.Grpc.Services;
using ClientRegistration = ThreadsIntegration::PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Extensions.ServiceCollectionExtensions;
using ThreadClient = ThreadsIntegration::PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Services.ThreadGrpcClient;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadGrpcClientTests
{
    [Fact]
    public void Registration_ResolvesBothThreadClients()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        ClientRegistration.AddThreadClient(services);
        ClientRegistration.AddThreadMemberClient(services);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IThreadClient>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IThreadMemberClient>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GetThreadPreview_OnlyAcceptsValidThreadId(bool validId)
    {
        var threadId = Guid.NewGuid();
        var response = new ClientModels.ThreadPreviewResponse
        {
            Id = validId ? threadId.ToString() : "invalid",
            Name = "Trip",
            CurrencyCode = "PLN",
            ThreadType = new ClientModels.ThreadTypeResponsePreviewDto { Id = 1, Code = "trip", Name = "Trip" },
            UpdatedAt = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow)
        };
        var client = CreateClient(new StubThreadsClient { Preview = response });

        var result = await client.GetThreadPreviewAsync(threadId, "token", CancellationToken.None);

        Assert.Equal(validId, result.IsSuccess);
        if (validId)
            Assert.Equal(threadId, result.Data!.Id);
        else
            Assert.IsType<BadGateway>(result.Error);
    }

    [Theory]
    [InlineData("valid")]
    [InlineData("missing")]
    [InlineData("invalid")]
    public async Task GetThreadDetails_ValidatesMemberProfileId(string profileKind)
    {
        var threadId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var profileId = Guid.NewGuid();
        var member = new ClientModels.ThreadMemberResponse
        {
            Id = memberId.ToString(),
            ThreadId = threadId.ToString(),
            DisplayName = "Alice",
            Role = new ClientModels.ThreadMemberRoleDto { Id = 1, Name = "Owner" }
        };
        if (profileKind != "missing")
            member.ProfileId = profileKind == "valid" ? profileId.ToString() : "invalid";
        var response = CreateDetails(threadId);
        response.Members.Add(member);
        var client = CreateClient(new StubThreadsClient { Details = response });

        var result = await client.GetThreadByIdAsync(threadId, "token", CancellationToken.None);

        if (profileKind == "invalid")
        {
            Assert.False(result.IsSuccess);
            Assert.IsType<BadGateway>(result.Error);
            return;
        }

        Assert.True(result.IsSuccess);
        Assert.Equal(threadId, result.Data!.Id);
        var parsedMember = Assert.Single(result.Data.Members);
        Assert.Equal(memberId, parsedMember.Id);
        Assert.Equal(profileKind == "valid" ? profileId : (Guid?)null, parsedMember.ProfileId);
    }

    [Fact]
    public async Task GetThreadDetails_RejectsInvalidThreadId()
    {
        var response = CreateDetails(Guid.NewGuid());
        response.Id = "invalid";
        var client = CreateClient(new StubThreadsClient { Details = response });

        var result = await client.GetThreadByIdAsync(Guid.NewGuid(), "token", CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.IsType<BadGateway>(result.Error);
    }

    private static ThreadClient CreateClient(StubThreadsClient client) =>
        new(client, NullLogger<ThreadClient>.Instance);

    private static ClientModels.ThreadDetailsResponse CreateDetails(Guid threadId) => new()
    {
        Id = threadId.ToString(),
        Name = "Trip",
        CurrencyCode = "PLN",
        ThreadType = new ClientModels.ThreadTypeResponsePreviewDto { Id = 1, Code = "trip", Name = "Trip" },
        UpdatedAt = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow)
    };

    private sealed class StubThreadsClient : ClientServices.ThreadsGrpc.ThreadsGrpcClient
    {
        public ClientModels.ThreadPreviewResponse Preview { get; init; } = new();
        public ClientModels.ThreadDetailsResponse Details { get; init; } = new();

        public override AsyncUnaryCall<ClientModels.ThreadPreviewResponse> GetThreadPreviewByIdAsync(
            ClientServices.GetThreadByIdRequest request, Metadata? headers = null,
            DateTime? deadline = null, CancellationToken cancellationToken = default) => Completed(Preview);

        public override AsyncUnaryCall<ClientModels.ThreadDetailsResponse> GetThreadByIdAsync(
            ClientServices.GetThreadByIdRequest request, Metadata? headers = null,
            DateTime? deadline = null, CancellationToken cancellationToken = default) => Completed(Details);

        private static AsyncUnaryCall<T> Completed<T>(T response) => new(
            Task.FromResult(response), Task.FromResult(new Metadata()),
            () => Status.DefaultSuccess, () => new Metadata(), () => { });
    }
}
