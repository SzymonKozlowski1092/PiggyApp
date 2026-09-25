using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Mappers;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetExpensesByThreadId
{
    public sealed class GetExpensesByThreadIdQueryHandlerTests
    {
        [Theory]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public async Task Handle_WithoutAuthenticatedUser_ReturnsUnauthorizedWithoutAccessingDependencies(
            bool isAuthenticated, bool hasUserId)
        {
            var context = new UserContext(isAuthenticated, hasUserId ? Guid.NewGuid() : null);
            var members = new ThreadMemberClient();
            var repository = new ExpenseRepository();
            var handler = CreateHandler(context, members, repository);

            var result = await handler.Handle(new GetExpensesByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<Unauthorized>(result.Error);
            Assert.Equal(0, members.Calls);
            Assert.Equal(0, repository.Calls);
        }

        [Fact]
        public async Task Handle_WhenMembershipFails_PreservesErrorWithoutReadingExpenses()
        {
            var error = new Forbidden("The user is not a member of this thread.");
            var members = new ThreadMemberClient
            {
                Result = ApplicationResult<ThreadMemberResponseDto>.Failure(error)
            };
            var repository = new ExpenseRepository();
            var handler = CreateHandler(new UserContext(true, Guid.NewGuid()), members, repository);

            var result = await handler.Handle(new GetExpensesByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Same(error, result.Error);
            Assert.Equal(1, members.Calls);
            Assert.Equal(0, repository.Calls);
        }

        [Theory]
        [InlineData(SortDirection.Ascending, true)]
        [InlineData(SortDirection.Descending, false)]
        public async Task Handle_ForThreadMember_ForwardsParametersAndMapsExpensesInRepositoryOrder(
            SortDirection direction, bool hasCursor)
        {
            var context = new UserContext(true, Guid.NewGuid());
            var request = new GetExpensesByThreadIdQuery(
                Guid.NewGuid(), hasCursor ? Guid.NewGuid() : null, 7, direction);
            var expenses = new[] { CreateExpense(request.ThreadId, "Dinner"), CreateExpense(request.ThreadId, "Lunch") };
            var members = new ThreadMemberClient();
            var repository = new ExpenseRepository { Expenses = expenses };
            var handler = CreateHandler(context, members, repository);
            using var cancellation = new CancellationTokenSource();

            var result = await handler.Handle(request, cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equal(expenses.Select(ToExpectedPreview), result.Data!);
            Assert.Equal(1, members.Calls);
            Assert.Equal(new GetThreadMemberQuery(request.ThreadId, context.UserId!.Value), members.Query);
            Assert.Equal(context.AccessToken, members.AccessToken);
            Assert.Equal(cancellation.Token, members.CancellationToken);
            Assert.Equal(1, repository.Calls);
            Assert.Equal(request, repository.Query);
            Assert.Equal(cancellation.Token, repository.CancellationToken);
        }

        [Fact]
        public async Task Handle_WhenThreadHasNoExpenses_ReturnsSuccessfulEmptyList()
        {
            var repository = new ExpenseRepository();
            var handler = CreateHandler(new UserContext(true, Guid.NewGuid()), new ThreadMemberClient(), repository);

            var result = await handler.Handle(new GetExpensesByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
            Assert.Equal(1, repository.Calls);
        }

        private static GetExpensesByThreadIdQueryHandler CreateHandler(
            IUserContext context, IThreadMemberClient members, IExpenseRepository repository)
        {
            var mapper = new MapperConfiguration(
                configuration => configuration.AddProfile<ExpensesMapper>(), NullLoggerFactory.Instance).CreateMapper();
            return new GetExpensesByThreadIdQueryHandler(
                context, members, repository, mapper, NullLogger<GetExpensesByThreadIdQueryHandler>.Instance);
        }

        private static Expense CreateExpense(Guid threadId, string name)
        {
            var memberId = Guid.NewGuid();
            var createdAt = new DateTimeOffset(2026, 9, 24, 12, 0, 0, TimeSpan.Zero);
            var result = Expense.Create(name, CurrencySnapshot.Create("EUR", 2).Value!,
                CurrencySnapshot.Create("PLN", 2).Value!, 4.2m, createdAt.AddDays(-1), memberId, threadId, createdAt);
            Assert.True(result.IsSuccess);
            var expense = result.Value!;
            var update = expense.Update(
                payers: [new CreatePayer(memberId, 12.5m)],
                items: [new CreateExpenseItem("Meal", 6.25m, 2m, new EqualSplit([memberId]))],
                editedAt: createdAt.AddMinutes(1));
            Assert.True(update.IsSuccess);
            return expense;
        }

        private static ExpensePreviewResponseDto ToExpectedPreview(Expense expense) => new(
            expense.Id, expense.ThreadId, expense.Name.Value, "EUR", 4.2m, 12.5m, 52.5m,
            expense.ExpenseDate, expense.CreatedAt, expense.UpdatedAt);

        private sealed class UserContext(bool isAuthenticated, Guid? userId) : IUserContext
        {
            public Guid? UserId => userId;
            public bool IsAuthenticated => isAuthenticated;
            public string Email => "member@example.com";
            public string? AccessToken => "test-access-token";
        }

        private sealed class ThreadMemberClient : IThreadMemberClient
        {
            public ApplicationResult<ThreadMemberResponseDto> Result { get; init; } =
                ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                    Guid.NewGuid(), "Member", Guid.NewGuid(), new ThreadMemberRoleResponseDto(1, "Member"), Guid.NewGuid()));
            public int Calls { get; private set; }
            public GetThreadMemberQuery? Query { get; private set; }
            public string? AccessToken { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
                GetThreadMemberQuery query, string accessToken, CancellationToken ct = default)
            {
                Calls++;
                Query = query;
                AccessToken = accessToken;
                CancellationToken = ct;
                return Task.FromResult(Result);
            }
        }

        private sealed class ExpenseRepository : IExpenseRepository
        {
            public IEnumerable<Expense> Expenses { get; init; } = [];
            public int Calls { get; private set; }
            public GetExpensesByThreadIdQuery? Query { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<IEnumerable<Expense>> GetThreadExpensesAsync(
                Guid threadId, Guid? cursor, int count, SortDirection sortDirection, CancellationToken ct)
            {
                Calls++;
                Query = new GetExpensesByThreadIdQuery(threadId, cursor, count, sortDirection);
                CancellationToken = ct;
                return Task.FromResult(Expenses);
            }

            public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
            public Task CreateAsync(Expense expense, CancellationToken ct) => throw new NotSupportedException();
        }
    }
}
