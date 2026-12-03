using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using Xunit;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadParticipantsQueryTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task UnauthenticatedUser_DoesNotAuthorizeOrRead(bool authenticated, bool hasUserId)
    {
        using var context = new ParticipantsTestContext();
        context.User.IsAuthenticated = authenticated;
        if (!hasUserId)
            context.User.UserId = null;

        var result = await context.Mediator.Send(new GetThreadParticipantsQuery(Guid.NewGuid()));

        Assert.IsType<Unauthorized>(result.Error);
        Assert.Equal(0, context.Authorization.Calls);
        Assert.Equal(0, context.Repository.Calls);
    }

    [Fact]
    public async Task Nonmember_CannotReadCurrentOrHistoricalParticipants()
    {
        using var context = new ParticipantsTestContext();
        var error = new Forbidden("Not a member");
        context.Authorization.Result = ApplicationResult.Failure(error);

        var result = await context.Mediator.Send(new GetThreadParticipantsQuery(Guid.NewGuid()));

        Assert.Same(error, result.Error);
        Assert.Equal(0, context.Repository.Calls);
    }

    [Fact]
    public async Task MissingOrDeletedThread_ReturnsNotFound()
    {
        using var context = new ParticipantsTestContext();

        var result = await context.Mediator.Send(new GetThreadParticipantsQuery(Guid.NewGuid()));

        Assert.IsType<NotFound>(result.Error);
    }

    [Fact]
    public async Task AuthorizedMember_ReceivesCurrentPlaceholdersAndHistoricalParticipants()
    {
        using var context = new ParticipantsTestContext();
        var thread = GroupThread.Create(context.User.UserId!.Value, "Owner", "Trip", "PLN").Value!;
        Assert.True(thread.AddMember("Placeholder", ThreadMemberRoleConstants.MemberId).IsSuccess);
        Assert.True(thread.AddMember("Former", ThreadMemberRoleConstants.MemberId, Guid.NewGuid()).IsSuccess);
        Assert.True(thread.AddMember("Deleted", ThreadMemberRoleConstants.MemberId, Guid.NewGuid()).IsSuccess);
        var former = thread.Members.Single(member => member.DisplayName.Value == "Former");
        var deleted = thread.Members.Single(member => member.DisplayName.Value == "Deleted");
        Assert.True(former.Leave().IsSuccess);
        Assert.True(thread.DeleteMember(deleted.Id).IsSuccess);
        context.Repository.Thread = thread;
        using var cancellation = new CancellationTokenSource();

        var result = await context.ThreadModule.GetThreadParticipantsAsync(thread.Id, cancellation.Token);

        Assert.True(result.IsSuccess);
        Assert.Equal(thread.Id, result.Data!.ThreadId);
        Assert.Equal("PLN", result.Data.CurrencyCode);
        Assert.Equal(4, result.Data.Members.Count);
        var participants = result.Data.Members.ToDictionary(member => member.DisplayName);
        Assert.True(participants["Owner"].IsActive);
        Assert.Equal(context.User.UserId, participants["Owner"].ProfileId);
        Assert.True(participants["Placeholder"].IsActive);
        Assert.Null(participants["Placeholder"].ProfileId);
        Assert.False(participants["Former"].IsActive);
        Assert.Null(participants["Former"].ProfileId);
        Assert.Equal(former.Id, participants["Former"].ThreadMemberId);
        Assert.False(participants["Deleted"].IsActive);
        Assert.Equal(deleted.ProfileId, participants["Deleted"].ProfileId);
        Assert.Equal(thread.Id, context.Authorization.ThreadId);
        Assert.Equal(context.User.UserId, context.Authorization.ProfileId);
        Assert.Equal(cancellation.Token, context.Authorization.CancellationToken);
        Assert.Equal(thread.Id, context.Repository.ThreadId);
        Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
    }
}

internal sealed class ParticipantsTestContext : IDisposable
{
    private readonly ServiceProvider provider;
    public TestUserContext User { get; } = new();
    public TestAuthorization Authorization { get; } = new();
    public TestRepository Repository { get; } = new();
    public IMediator Mediator => provider.GetRequiredService<IMediator>();
    public IThreadClient ThreadModule => provider.GetRequiredService<IThreadClient>();

    public ParticipantsTestContext()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton<IUserContext>(User);
        services.AddSingleton<IThreadAuthorizationService>(Authorization);
        services.AddSingleton<IThreadRepository>(Repository);
        provider = services.BuildServiceProvider();
    }

    public void Dispose() => provider.Dispose();

    internal sealed class TestUserContext : IUserContext
    {
        public Guid? UserId { get; set; } = Guid.NewGuid();
        public bool IsAuthenticated { get; set; } = true;
        public string Email => "member@example.test";
    }

    internal sealed class TestAuthorization : IThreadAuthorizationService
    {
        public ApplicationResult Result { get; set; } = ApplicationResult.Success();
        public int Calls { get; private set; }
        public Guid? ThreadId { get; private set; }
        public Guid? ProfileId { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public Task<ApplicationResult> RequireMembershipAsync(Guid threadId, Guid profileId, CancellationToken cancellationToken = default)
        {
            Calls++;
            ThreadId = threadId;
            ProfileId = profileId;
            CancellationToken = cancellationToken;
            return Task.FromResult(Result);
        }

        public Task<ApplicationResult> RequireAnyRoleAsync(Guid threadId, Guid profileId,
            IReadOnlyCollection<int> allowedRoleIds, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    internal sealed class TestRepository : IThreadRepository
    {
        public DomainThread? Thread { get; set; }
        public int Calls { get; private set; }
        public Guid? ThreadId { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public Task<DomainThread?> GetByIdWithAllMembersAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Calls++;
            ThreadId = id;
            CancellationToken = cancellationToken;
            return Task.FromResult(Thread);
        }

        public Task<DomainThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<DomainThread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<(IEnumerable<DomainThread> Threads, int TotalCount)> GetAllUserMatchingAsync(Guid userId,
            string? searchPhrase, int pageSize, int pageNumber, ThreadTypeFilter? threadType,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
