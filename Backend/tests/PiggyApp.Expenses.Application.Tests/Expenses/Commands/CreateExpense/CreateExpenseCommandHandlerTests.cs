using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Commands.CreateExpense
{
    public sealed class CreateExpenseCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithItemsAndPayers_PersistsCompleteExpenseOnceAndReturnsSavedDetails()
        {
            var context = new ExpenseCommandTestContext();
            var request = context.CreateRequest();
            using var cancellation = new CancellationTokenSource();
            context.Work.BeforeSave = () =>
            {
                var expense = Assert.IsType<Domain.Entities.Expense>(context.Repository.Expense);
                Assert.Single(expense.Items);
                Assert.Single(expense.Payers);
                Assert.Equal(12.5m, expense.TotalOriginalCurrency.Value);
                Assert.Equal(52.5m, expense.TotalThreadCurrency.Value);
            };
            context.Repository.BeforeRead = () => Assert.Equal(1, context.Work.Calls);

            var result = await context.CreateHandler().Handle(request, cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(request.Name, result.Data.Name);
            Assert.Equal(request.ThreadId, result.Data.ThreadId);
            Assert.Equal(request.CreatedByThreadMemberId, result.Data.CreatedByThreadMemberId);
            Assert.Equal(request.ExpenseDate, result.Data.ExpenseDate);
            Assert.Equal("EUR", result.Data.OriginalCurrencyCode);
            Assert.Equal("PLN", result.Data.ThreadCurrencyCode);
            Assert.Equal(12.5m, result.Data.TotalOriginalCurrency);
            Assert.Equal(52.5m, result.Data.TotalThreadCurrency);
            var item = Assert.Single(result.Data.Items);
            Assert.Equal("Dinner", item.Name);
            Assert.Equal(6.25m, item.UnitCostOriginalCurrency);
            Assert.Equal(2m, item.Quantity);
            Assert.Equal(1, item.SplitMethod.Id);
            Assert.Equal("Equal", item.SplitMethod.Name);
            Assert.Equal(context.MemberId, Assert.Single(item.Allocations).ThreadMemberId);
            var payer = Assert.Single(result.Data.Payers);
            Assert.Equal(context.MemberId, payer.ThreadMemberId);
            Assert.Equal(12.5m, payer.AmountPaidOriginalCurrency);
            Assert.Equal(52.5m, payer.AmountPaidThreadCurrency);
            Assert.Equal(1, context.Repository.CreateCalls);
            Assert.Equal(1, context.Repository.ReadCalls);
            Assert.Equal(result.Data.Id, context.Repository.LastReadId);
            Assert.Equal(1, context.Work.Calls);
            Assert.Equal(request.ThreadId, context.Threads.ThreadId);
            Assert.Equal(context.User.AccessToken, context.Threads.AccessToken);
            Assert.Equal(cancellation.Token, context.Threads.CancellationToken);
            Assert.Equal(cancellation.Token, context.Factory.CancellationToken);
            Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
            Assert.Equal(cancellation.Token, context.Work.CancellationToken);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WithoutCollections_CreatesEmptyExpense(bool useEmptyCollections)
        {
            var context = new ExpenseCommandTestContext();
            var request = context.CreateRequest() with
            {
                Payers = useEmptyCollections ? [] : null,
                Items = useEmptyCollections ? [] : null
            };

            var result = await context.CreateHandler().Handle(request, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(0m, result.Data!.TotalOriginalCurrency);
            Assert.Equal(0m, result.Data.TotalThreadCurrency);
            Assert.Empty(result.Data.Items);
            Assert.Empty(result.Data.Payers);
            Assert.Equal(1, context.Repository.CreateCalls);
            Assert.Equal(1, context.Work.Calls);
        }

        [Theory]
        [InlineData("mismatched-payers")]
        [InlineData("missing-items")]
        [InlineData("missing-payers")]
        [InlineData("invalid-item")]
        [InlineData("duplicated-payer")]
        [InlineData("invalid-allocation")]
        public async Task Handle_WithInvalidCollections_DoesNotCreateOrSaveExpense(string invalidCase)
        {
            var context = new ExpenseCommandTestContext();
            var request = context.CreateRequest();
            request = invalidCase switch
            {
                "mismatched-payers" => request with { Payers = [new UpdateExpensePayerRequestDto(context.MemberId, 1m)] },
                "missing-items" => request with { Items = null },
                "missing-payers" => request with { Payers = null },
                "invalid-item" => request with
                {
                    Items = [new UpdateExpenseItemRequest("", 6.25m, 2m, 1, [context.MemberId])]
                },
                "duplicated-payer" => request with
                {
                    Payers = [new UpdateExpensePayerRequestDto(context.MemberId, 6.25m),
                        new UpdateExpensePayerRequestDto(context.MemberId, 6.25m)]
                },
                _ => request with { Items = [new UpdateExpenseItemRequest("Dinner", 6.25m, 2m, 1, [])] }
            };

            var result = await context.CreateHandler().Handle(request, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Null(result.Data);
            Assert.Equal(0, context.Repository.CreateCalls);
            Assert.Equal(0, context.Repository.ReadCalls);
            Assert.Equal(0, context.Work.Calls);
        }

        [Theory]
        [InlineData(false, true, true)]
        [InlineData(true, false, true)]
        [InlineData(true, true, false)]
        public async Task Handle_WithoutAuthenticatedUser_ReturnsUnauthorizedWithoutAccessingDependencies(
            bool authenticated, bool hasUserId, bool hasToken)
        {
            var context = new ExpenseCommandTestContext();
            context.User.IsAuthenticated = authenticated;
            context.User.UserId = hasUserId ? Guid.NewGuid() : null;
            context.User.AccessToken = hasToken ? "token" : null;

            var result = await context.CreateHandler().Handle(context.CreateRequest(), CancellationToken.None);

            Assert.IsType<Unauthorized>(result.Error);
            Assert.Equal(0, context.Threads.Calls);
            Assert.Equal(0, context.Factory.Calls);
            Assert.Equal(0, context.Repository.CreateCalls);
            Assert.Equal(0, context.Work.Calls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenDependencyFails_PreservesErrorWithoutSaving(bool factoryFails)
        {
            var context = new ExpenseCommandTestContext();
            var error = new BadGateway("Dependency unavailable.");
            if (factoryFails)
                context.Factory.Error = error;
            else
                context.Threads.Error = error;

            var result = await context.CreateHandler().Handle(context.CreateRequest(), CancellationToken.None);

            Assert.Same(error, result.Error);
            Assert.Equal(factoryFails ? 1 : 0, context.Factory.Calls);
            Assert.Equal(0, context.Repository.CreateCalls);
            Assert.Equal(0, context.Repository.ReadCalls);
            Assert.Equal(0, context.Work.Calls);
        }
    }
}
