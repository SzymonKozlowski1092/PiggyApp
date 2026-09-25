using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.ExpenseItemAllocations.Dtos;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Responses;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Mappers;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById;
using PiggyApp.Expenses.Application.SplitMethods.Dtos;
using PiggyApp.Expenses.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetExpenseById
{
    public sealed class GetExpenseByIdQueryHandlerTests
    {
        [Theory]
        [InlineData(false, true, true)]
        [InlineData(true, false, true)]
        [InlineData(false, false, true)]
        [InlineData(true, true, false)]
        public async Task Handle_WithoutAuthenticatedUser_ReturnsUnauthorizedWithoutAccessingDependencies(
            bool isAuthenticated, bool hasUserId, bool hasAccessToken)
        {
            var context = new UserContext(
                isAuthenticated, hasUserId ? Guid.NewGuid() : null, hasAccessToken ? "test-access-token" : null);
            var members = new ThreadMemberClient();
            var repository = new ExpenseRepository();

            var result = await CreateHandler(context, members, repository).Handle(
                new GetExpenseByIdQuery(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<Unauthorized>(result.Error);
            Assert.Equal(0, members.Calls);
            Assert.Equal(0, repository.Calls);
        }

        [Fact]
        public async Task Handle_WhenExpenseDoesNotExist_ReturnsNotFoundWithoutCheckingMembership()
        {
            var members = new ThreadMemberClient();
            var repository = new ExpenseRepository();
            var request = new GetExpenseByIdQuery(Guid.NewGuid(), Guid.NewGuid());
            using var cancellation = new CancellationTokenSource();

            var result = await CreateHandler(new UserContext(true, Guid.NewGuid()), members, repository)
                .Handle(request, cancellation.Token);

            Assert.True(result.IsFailure);
            Assert.IsType<NotFound>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(0, members.Calls);
            Assert.Equal(1, repository.Calls);
            Assert.Equal(request.ExpenseId, repository.ExpenseId);
            Assert.Equal(cancellation.Token, repository.CancellationToken);
        }

        [Fact]
        public async Task Handle_WhenExpenseIsDeleted_ReturnsNotFoundWithoutCheckingMembership()
        {
            var expense = CreateExpense(Guid.NewGuid());
            Assert.True(expense.Delete(expense.UpdatedAt.AddMinutes(1)).IsSuccess);
            var members = new ThreadMemberClient();
            var repository = new ExpenseRepository { Expense = expense };

            var result = await CreateHandler(new UserContext(true, Guid.NewGuid()), members, repository)
                .Handle(new GetExpenseByIdQuery(expense.ThreadId, expense.Id), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<NotFound>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(0, members.Calls);
            Assert.Equal(1, repository.Calls);
        }

        [Fact]
        public async Task Handle_WhenExpenseBelongsToAnotherThread_ReturnsNotFoundWithoutCheckingMembership()
        {
            var context = new UserContext(true, Guid.NewGuid());
            var expense = CreateExpense(Guid.NewGuid());
            var request = new GetExpenseByIdQuery(Guid.NewGuid(), expense.Id);
            var repository = new ExpenseRepository { Expense = expense };
            var members = new ThreadMemberClient
            {
                Result = ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                    Guid.NewGuid(), "Reader", context.UserId!.Value,
                    new ThreadMemberRoleResponseDto(1, "Member"), request.ThreadId))
            };

            var result = await CreateHandler(context, members, repository).Handle(request, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<NotFound>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, repository.Calls);
            Assert.Equal(expense.Id, repository.ExpenseId);
            Assert.Equal(0, members.Calls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenMembershipFails_PreservesError(bool serviceUnavailable)
        {
            IApplicationError error = serviceUnavailable
                ? new BadGateway("The thread service is unavailable.")
                : new Forbidden("The user is not a member of this thread.");
            var context = new UserContext(true, Guid.NewGuid());
            var expense = CreateExpense(Guid.NewGuid());
            var repository = new ExpenseRepository { Expense = expense };
            var members = new ThreadMemberClient
            {
                Result = ApplicationResult<ThreadMemberResponseDto>.Failure(error)
            };

            var result = await CreateHandler(context, members, repository).Handle(
                new GetExpenseByIdQuery(expense.ThreadId, expense.Id), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Same(error, result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, repository.Calls);
            Assert.Equal(1, members.Calls);
            Assert.Equal(new GetThreadMemberQuery(expense.ThreadId, context.UserId!.Value), members.Query);
        }

        [Fact]
        public async Task Handle_ForThreadMemberWhoIsNotExpenseParticipant_ReturnsFullDetailsAndForwardsParameters()
        {
            var context = new UserContext(true, Guid.NewGuid());
            var expense = CreateExpense(Guid.NewGuid());
            var reader = new ThreadMemberResponseDto(
                Guid.NewGuid(), "Reader", context.UserId!.Value,
                new ThreadMemberRoleResponseDto(1, "Member"), expense.ThreadId);
            var members = new ThreadMemberClient
            {
                Result = ApplicationResult<ThreadMemberResponseDto>.Success(reader)
            };
            var repository = new ExpenseRepository { Expense = expense };
            using var cancellation = new CancellationTokenSource();

            var result = await CreateHandler(context, members, repository).Handle(
                new GetExpenseByIdQuery(expense.ThreadId, expense.Id), cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equivalent(ToExpectedDetails(expense), result.Data, strict: true);
            Assert.NotEqual(expense.CreatedByThreadMemberId, reader.Id);
            Assert.DoesNotContain(expense.Payers, payer => payer.ThreadMemberId == reader.Id);
            Assert.DoesNotContain(expense.Items.SelectMany(item => item.Allocations),
                allocation => allocation.ThreadMemberId == reader.Id);
            Assert.Equal(1, repository.Calls);
            Assert.Equal(expense.Id, repository.ExpenseId);
            Assert.Equal(cancellation.Token, repository.CancellationToken);
            Assert.Equal(1, members.Calls);
            Assert.Equal(new GetThreadMemberQuery(expense.ThreadId, context.UserId.Value), members.Query);
            Assert.Equal(context.AccessToken, members.AccessToken);
            Assert.Equal(cancellation.Token, members.CancellationToken);
        }

        private static GetExpenseByIdQueryHandler CreateHandler(
            IUserContext context, IThreadMemberClient members, IExpenseRepository repository)
        {
            var mapper = new MapperConfiguration(
                configuration => configuration.AddMaps(typeof(ExpensesMapper).Assembly),
                NullLoggerFactory.Instance).CreateMapper();
            return new GetExpenseByIdQueryHandler(
                context, members, repository, mapper, NullLogger<GetExpenseByIdQueryHandler>.Instance);
        }

        private static Expense CreateExpense(Guid threadId)
        {
            var firstMemberId = Guid.NewGuid();
            var secondMemberId = Guid.NewGuid();
            var createdAt = new DateTimeOffset(2026, 9, 24, 12, 0, 0, TimeSpan.Zero);
            var result = Expense.Create("Dinner and coffee", CurrencySnapshot.Create("EUR", 2).Value!,
                CurrencySnapshot.Create("PLN", 2).Value!, 4.2m, createdAt.AddDays(-1), firstMemberId, threadId, createdAt);
            Assert.True(result.IsSuccess);
            var expense = result.Value!;
            var update = expense.Update(
                payers: [new CreatePayer(firstMemberId, 10m), new CreatePayer(secondMemberId, 7.5m)],
                items:
                [
                    new CreateExpenseItem("Dinner", 6.25m, 2m, new EqualSplit([firstMemberId, secondMemberId]), 0),
                    new CreateExpenseItem("Coffee", 2.5m, 2m, new EqualSplit([secondMemberId]), 1)
                ],
                editedAt: createdAt.AddMinutes(3));
            Assert.True(update.IsSuccess);

            // EF loads the navigation separately from the aggregate's domain factory.
            var splitMethod = SplitMethod.CreateSeed(SplitMethodConstants.EqualId, SplitMethodConstants.EqualName, true);
            foreach (var item in expense.Items)
                typeof(ExpenseItem).GetProperty(nameof(ExpenseItem.SplitMethod))!.SetValue(item, splitMethod);

            return expense;
        }

        private static ExpenseDetailsResponseDto ToExpectedDetails(Expense expense)
        {
            var items = expense.Items.ToArray();
            var payers = expense.Payers.ToArray();
            var splitMethod = new SplitMethodResponseDto(SplitMethodConstants.EqualId, SplitMethodConstants.EqualName);

            return new ExpenseDetailsResponseDto(
                expense.Id, expense.CreatedByThreadMemberId, expense.ThreadId, "Dinner and coffee", "EUR", "PLN",
                17.5m, 73.5m, expense.ExpenseDate, expense.UpdatedAt,
                [
                    new ExpenseItemResponseDto(items[0].Id, expense.Id, 0, "Dinner", 6.25m, 2m, 12.5m, 52.5m,
                        splitMethod,
                        [
                            new ExpenseItemAllocationResponseDto(items[0].Id, payers[0].ThreadMemberId, 6.25m, 26.25m),
                            new ExpenseItemAllocationResponseDto(items[0].Id, payers[1].ThreadMemberId, 6.25m, 26.25m)
                        ]),
                    new ExpenseItemResponseDto(items[1].Id, expense.Id, 1, "Coffee", 2.5m, 2m, 5m, 21m,
                        splitMethod,
                        [new ExpenseItemAllocationResponseDto(items[1].Id, payers[1].ThreadMemberId, 5m, 21m)])
                ],
                [
                    new ExpensePayerResponseDto(expense.Id, payers[0].ThreadMemberId, 10m, 42m),
                    new ExpensePayerResponseDto(expense.Id, payers[1].ThreadMemberId, 7.5m, 31.5m)
                ]);
        }

        private sealed class UserContext(
            bool isAuthenticated, Guid? userId, string? accessToken = "test-access-token") : IUserContext
        {
            public Guid? UserId => userId;
            public bool IsAuthenticated => isAuthenticated;
            public string Email => "member@example.com";
            public string? AccessToken => accessToken;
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
            public Expense? Expense { get; init; }
            public int Calls { get; private set; }
            public Guid ExpenseId { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct)
            {
                Calls++;
                ExpenseId = id;
                CancellationToken = ct;
                return Task.FromResult(Expense);
            }

            public Task<IEnumerable<Expense>> GetThreadExpensesAsync(
                Guid threadId, Guid? cursor, int count, SortDirection sortDirection, CancellationToken ct) =>
                throw new NotSupportedException();

            public Task CreateAsync(Expense expense, CancellationToken ct) => throw new NotSupportedException();
        }
    }
}
