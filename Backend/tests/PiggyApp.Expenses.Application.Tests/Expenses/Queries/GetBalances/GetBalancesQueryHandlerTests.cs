using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;
using PiggyApp.Expenses.Domain.Models;
using PiggyApp.Expenses.Domain.Services;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetBalances;

public sealed class GetBalancesQueryHandlerTests
{
    [Theory]
    [InlineData(false, true, "token")]
    [InlineData(true, false, "token")]
    [InlineData(true, true, null)]
    [InlineData(true, true, "")]
    [InlineData(true, true, "   ")]
    public async Task Handle_WithoutAuthenticatedUserAndToken_ReturnsUnauthorizedWithoutAccessingDependencies(
        bool isAuthenticated, bool hasUserId, string? token)
    {
        var context = new UserContext(isAuthenticated, hasUserId ? Guid.NewGuid() : null, token);
        var threads = new ThreadClient();
        var calculator = new BalanceCalculator();

        var result = await CreateHandler(context, threads, calculator).Handle(new GetBalancesQuery(Guid.NewGuid()), default);

        Assert.True(result.IsFailure);
        Assert.IsType<Unauthorized>(result.Error);
        Assert.Null(result.Data);
        Assert.Equal(0, threads.Calls);
        Assert.Equal(0, calculator.Calls);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(502)]
    public async Task Handle_WhenThreadsRequestFails_PreservesErrorWithoutCalculatingBalances(int status)
    {
        IApplicationError error = status switch
        {
            401 => new Unauthorized("Session expired."),
            403 => new Forbidden("Not a thread member."),
            404 => new NotFound("Thread does not exist."),
            _ => new BadGateway("Threads service is unavailable.")
        };
        var threads = new ThreadClient { Result = ApplicationResult<ThreadParticipantsResponseDto>.Failure(error) };
        var calculator = new BalanceCalculator();

        var result = await CreateHandler(AuthenticatedUser(), threads, calculator)
            .Handle(new GetBalancesQuery(Guid.NewGuid()), default);

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.Null(result.Data);
        Assert.Equal(1, threads.Calls);
        Assert.Equal(0, calculator.Calls);
    }

    [Fact]
    public async Task Handle_WaitsForAuthorizedParticipantsBeforeCalculatingAndForwardsParameters()
    {
        var request = new GetBalancesQuery(Guid.NewGuid());
        var user = AuthenticatedUser();
        var pending = new TaskCompletionSource<ApplicationResult<ThreadParticipantsResponseDto>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var threads = new ThreadClient { PendingResult = pending.Task };
        var calculator = new BalanceCalculator();
        using var cancellation = new CancellationTokenSource();

        var operation = CreateHandler(user, threads, calculator).Handle(request, cancellation.Token);

        Assert.False(operation.IsCompleted);
        Assert.Equal(1, threads.Calls);
        Assert.Equal(0, calculator.Calls);
        pending.SetResult(ApplicationResult<ThreadParticipantsResponseDto>.Success(
            new ThreadParticipantsResponseDto(request.ThreadId, "EUR", [])));
        var result = await operation;

        Assert.True(result.IsSuccess);
        Assert.Equal(request.ThreadId, threads.ThreadId);
        Assert.Equal(user.AccessToken, threads.AccessToken);
        Assert.Equal(cancellation.Token, threads.CancellationToken);
        Assert.Equal(1, calculator.Calls);
        Assert.Equal(request.ThreadId, calculator.ThreadId);
        Assert.Equal(cancellation.Token, calculator.CancellationToken);
        Assert.Equal(request.ThreadId, result.Data!.ThreadId);
        Assert.Equal("EUR", result.Data.CurrencyCode);
        Assert.Empty(result.Data.Members);
    }

    [Fact]
    public async Task Handle_MergesParticipantsAndBalancesWithoutLosingOutstandingHistoricalOrUnknownMembers()
    {
        var threadId = Guid.NewGuid();
        var current = new ThreadParticipantResponseDto(Guid.NewGuid(), "Anna", Guid.NewGuid(), true);
        var placeholder = new ThreadParticipantResponseDto(Guid.NewGuid(), "Guest", null, true);
        var currentWithoutExpenses = new ThreadParticipantResponseDto(Guid.NewGuid(), "New member", Guid.NewGuid(), true);
        var historicalWithBalance = new ThreadParticipantResponseDto(Guid.NewGuid(), "Former member", Guid.NewGuid(), false);
        var historicalWithZero = new ThreadParticipantResponseDto(Guid.NewGuid(), "Settled member", null, false);
        var historicalWithoutExpenses = new ThreadParticipantResponseDto(Guid.NewGuid(), "Former guest", null, false);
        var unknownId = Guid.NewGuid();
        var threads = new ThreadClient
        {
            Result = ApplicationResult<ThreadParticipantsResponseDto>.Success(new ThreadParticipantsResponseDto(
                threadId, "PLN", [current, placeholder, currentWithoutExpenses, historicalWithBalance,
                    historicalWithZero, historicalWithoutExpenses]))
        };
        var calculator = new BalanceCalculator
        {
            Balances = [new(current.ThreadMemberId, -25m), new(placeholder.ThreadMemberId, 10m),
                new(historicalWithBalance.ThreadMemberId, 5m), new(historicalWithZero.ThreadMemberId, 0m),
                new(unknownId, 10m), new(Guid.NewGuid(), 0m)]
        };

        var result = await CreateHandler(AuthenticatedUser(), threads, calculator).Handle(new GetBalancesQuery(threadId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(threadId, result.Data!.ThreadId);
        Assert.Equal("PLN", result.Data.CurrencyCode);
        MemberBalanceResponseDto[] expected =
        [
            new(current.ThreadMemberId, current.DisplayName, current.ProfileId, true, -25m),
            new(placeholder.ThreadMemberId, placeholder.DisplayName, null, true, 10m),
            new(currentWithoutExpenses.ThreadMemberId, currentWithoutExpenses.DisplayName, currentWithoutExpenses.ProfileId, true, 0m),
            new(historicalWithBalance.ThreadMemberId, historicalWithBalance.DisplayName, historicalWithBalance.ProfileId, false, 5m),
            new(unknownId, null, null, false, 10m)
        ];
        Assert.Equal(expected.Length, result.Data.Members.Count);
        foreach (var member in expected)
            Assert.Equal(member, Assert.Single(result.Data.Members, actual => actual.ThreadMemberId == member.ThreadMemberId));
    }

    private static UserContext AuthenticatedUser() => new(true, Guid.NewGuid(), "test-access-token");

    private static GetBalancesQueryHandler CreateHandler(IUserContext user, IThreadClient threads, IBalanceCalculator calculator) =>
        new(user, threads, calculator, NullLogger<GetBalancesQueryHandler>.Instance);

    private sealed record UserContext(bool IsAuthenticated, Guid? UserId, string? AccessToken) : IUserContext
    {
        public string Email => "member@example.com";
    }

    private sealed class ThreadClient : IThreadClient
    {
        public ApplicationResult<ThreadParticipantsResponseDto> Result { get; init; } =
            ApplicationResult<ThreadParticipantsResponseDto>.Success(new ThreadParticipantsResponseDto(Guid.NewGuid(), "PLN", []));
        public Task<ApplicationResult<ThreadParticipantsResponseDto>>? PendingResult { get; init; }
        public int Calls { get; private set; }
        public Guid ThreadId { get; private set; }
        public string? AccessToken { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
            Guid threadId, string accessToken, CancellationToken ct)
        {
            Calls++;
            ThreadId = threadId;
            AccessToken = accessToken;
            CancellationToken = ct;
            return PendingResult ?? Task.FromResult(Result);
        }

        public Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(Guid threadId, string accessToken, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(Guid threadId, string accessToken, CancellationToken ct) =>
            throw new NotSupportedException();
    }

    private sealed class BalanceCalculator : IBalanceCalculator
    {
        public IReadOnlyList<ThreadMemberBalance> Balances { get; init; } = [];
        public int Calls { get; private set; }
        public Guid ThreadId { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public Task<IReadOnlyList<ThreadMemberBalance>> GetThreadBalancesAsync(Guid threadId, CancellationToken ct = default)
        {
            Calls++;
            ThreadId = threadId;
            CancellationToken = ct;
            return Task.FromResult(Balances);
        }
    }
}
