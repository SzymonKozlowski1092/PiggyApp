using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadById;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadPreviewById;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using Xunit;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadModuleQueriesTests
{
    [Fact]
    public async Task EmptyThreadId_IsRejectedBeforeLookingUpParticipants()
    {
        using var context = new ParticipantsTestContext();

        var result = await context.ThreadModule.GetThreadParticipantsAsync(Guid.Empty, default);

        Assert.IsType<BadRequest>(result.Error);
        Assert.Equal(0, context.Authorization.Calls);
        Assert.Equal(0, context.Repository.Calls);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(404)]
    public async Task Participants_PreserveApplicationErrors(int expectedStatus)
    {
        using var context = new ParticipantsTestContext();
        if (expectedStatus == 401)
            context.User.IsAuthenticated = false;
        if (expectedStatus == 403)
            context.Authorization.Result = ApplicationResult.Failure(new Forbidden("Not a member"));

        var result = await context.ThreadModule.GetThreadParticipantsAsync(Guid.NewGuid(), default);

        Assert.Equal(expectedStatus, result.Error!.Status);
        if (expectedStatus == 403)
            Assert.Equal("Not a member", result.Error.Message);
    }

    [Fact]
    public async Task Cancellation_StopsBeforeAuthorizingOrReadingParticipants()
    {
        using var context = new ParticipantsTestContext();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            context.ThreadModule.GetThreadParticipantsAsync(Guid.NewGuid(), cancellation.Token));

        Assert.Equal(0, context.Authorization.Calls);
        Assert.Equal(0, context.Repository.Calls);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ThreadLookup_ReturnsTheContractAndForwardsCancellation(bool preview)
    {
        var threadId = Guid.NewGuid();
        var handler = new RecordingHandler();
        using var cancellation = new CancellationTokenSource();
        using var provider = CreateProvider(handler);
        using var scope = provider.CreateScope();
        var threads = scope.ServiceProvider.GetRequiredService<IThreadClient>();

        if (preview)
        {
            var result = await threads.GetThreadPreviewAsync(threadId, cancellation.Token);
            Assert.Equal(threadId, result.Data!.Id);
            Assert.Equal("PLN", result.Data.CurrencyCode);
            Assert.Equal("GROUP", result.Data.ThreadType.Code);
            Assert.Equal(handler.UpdatedAt.UtcDateTime, result.Data.UpdatedAt.UtcDateTime);
        }
        else
        {
            var result = await threads.GetThreadByIdAsync(threadId, cancellation.Token);
            Assert.Equal(threadId, result.Data!.Id);
            var member = Assert.Single(result.Data.Members);
            Assert.Equal(threadId, member.ThreadId);
            Assert.Null(member.ProfileId);
            Assert.Equal("Member", member.Role.Name);
        }

        Assert.Equal(threadId, handler.ThreadId);
        Assert.Equal(cancellation.Token, handler.CancellationToken);
    }

    [Theory]
    [InlineData("wrong thread")]
    [InlineData("empty currency")]
    [InlineData("empty member")]
    [InlineData("empty profile")]
    [InlineData("duplicate members")]
    public async Task InvalidParticipants_AreRejectedAtModuleBoundary(string fault)
    {
        var threadId = Guid.NewGuid();
        var member = new ThreadParticipantResponseDto(Guid.NewGuid(), "Member", null, true);
        var response = new ThreadParticipantsResponseDto(threadId, "PLN", [member]);
        var handler = new RecordingHandler
        {
            Participants = fault switch
            {
                "wrong thread" => response with { ThreadId = Guid.NewGuid() },
                "empty currency" => response with { CurrencyCode = "" },
                "empty member" => response with { Members = [member with { ThreadMemberId = Guid.Empty }] },
                "empty profile" => response with { Members = [member with { ProfileId = Guid.Empty }] },
                "duplicate members" => response with { Members = [member, member] },
                _ => throw new ArgumentOutOfRangeException(nameof(fault))
            }
        };
        using var provider = CreateProvider(handler);
        using var scope = provider.CreateScope();
        var threads = scope.ServiceProvider.GetRequiredService<IThreadClient>();

        var result = await threads.GetThreadParticipantsAsync(threadId, default);

        Assert.IsType<BadGateway>(result.Error);
    }

    private static ServiceProvider CreateProvider(RecordingHandler handler)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton<IRequestHandler<GetThreadByIdQuery, ApplicationResult<ThreadDetailsResponseDto>>>(handler);
        services.AddSingleton<IRequestHandler<GetThreadPreviewByIdQuery, ApplicationResult<ThreadPreviewResponseDto>>>(handler);
        services.AddSingleton<IRequestHandler<GetThreadParticipantsQuery, ApplicationResult<ThreadParticipantsResponseDto>>>(handler);
        return services.BuildServiceProvider();
    }

    private sealed class RecordingHandler :
        IRequestHandler<GetThreadByIdQuery, ApplicationResult<ThreadDetailsResponseDto>>,
        IRequestHandler<GetThreadPreviewByIdQuery, ApplicationResult<ThreadPreviewResponseDto>>,
        IRequestHandler<GetThreadParticipantsQuery, ApplicationResult<ThreadParticipantsResponseDto>>
    {
        private readonly ThreadTypeResponsePreviewDto threadType = new(1, "GROUP", "Group");
        public Guid ThreadId { get; private set; }
        public CancellationToken CancellationToken { get; private set; }
        public DateTimeOffset UpdatedAt { get; } = new(2026, 9, 28, 12, 0, 0, TimeSpan.FromHours(2));
        public ThreadParticipantsResponseDto? Participants { get; init; }

        public Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(
            GetThreadByIdQuery request, CancellationToken cancellationToken)
        {
            ThreadId = request.ThreadId;
            CancellationToken = cancellationToken;
            return Task.FromResult(ApplicationResult<ThreadDetailsResponseDto>.Success(new(
                request.ThreadId, "Trip", "PLN", threadType, UpdatedAt,
                [new(Guid.NewGuid(), "Placeholder", null, new(1, "Member"), request.ThreadId)])));
        }

        public Task<ApplicationResult<ThreadPreviewResponseDto>> Handle(
            GetThreadPreviewByIdQuery request, CancellationToken cancellationToken)
        {
            ThreadId = request.ThreadId;
            CancellationToken = cancellationToken;
            return Task.FromResult(ApplicationResult<ThreadPreviewResponseDto>.Success(new(
                request.ThreadId, "Trip", "PLN", threadType, UpdatedAt)));
        }

        public Task<ApplicationResult<ThreadParticipantsResponseDto>> Handle(
            GetThreadParticipantsQuery request, CancellationToken cancellationToken) =>
            Task.FromResult(ApplicationResult<ThreadParticipantsResponseDto>.Success(Participants!));
    }
}
