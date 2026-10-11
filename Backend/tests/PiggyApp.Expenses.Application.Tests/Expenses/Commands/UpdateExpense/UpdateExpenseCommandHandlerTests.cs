using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Commands.UpdateExpense
{
    public sealed class UpdateExpenseCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithOmittedCollections_UpdatesNameAndPreservesExistingItemsAndPayers()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            var existingItem = Assert.Single(expense.Items);
            var existingPayer = Assert.Single(expense.Payers);

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, "Updated dinner", null, null),
                CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal("Updated dinner", result.Data!.Name);
            Assert.Equal(12.5m, result.Data.TotalOriginalCurrency);
            Assert.Equal(52.5m, result.Data.TotalThreadCurrency);
            Assert.Same(existingItem, Assert.Single(expense.Items));
            Assert.Same(existingPayer, Assert.Single(expense.Payers));
            Assert.Equal(existingItem.Id, Assert.Single(result.Data.Items).Id);
            Assert.Equal(context.MemberId, Assert.Single(result.Data.Payers).ThreadMemberId);
            Assert.Equal(ExpenseCommandTestContext.Now, result.Data.UpdatedAt);
            Assert.Equal(1, context.Work.Calls);
            Assert.Equal(0, context.Repository.CreateCalls);
        }

        [Fact]
        public async Task Handle_WithItemsAndPayers_ReplacesCollectionsAndReturnsSavedReferenceData()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            var otherMember = Guid.NewGuid();
            using var cancellation = new CancellationTokenSource();

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, "Coffee",
                    [new UpdateExpensePayerRequestDto(context.MemberId, 5m),
                        new UpdateExpensePayerRequestDto(otherMember, 10m)],
                    [new UpdateExpenseItemRequest("Coffee", 5m, 3m, 1, [context.MemberId, otherMember])]),
                cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equal(15m, result.Data!.TotalOriginalCurrency);
            Assert.Equal(63m, result.Data.TotalThreadCurrency);
            Assert.Equal(2, result.Data.Payers.Count);
            var item = Assert.Single(result.Data.Items);
            Assert.Equal("Coffee", item.Name);
            Assert.Equal(3m, item.Quantity);
            Assert.Equal(2, item.Allocations.Count);
            Assert.Equal(1, item.SplitMethod.Id);
            Assert.Equal("Equal", item.SplitMethod.Name);
            Assert.Equal(1, context.Work.Calls);
            Assert.Equal(cancellation.Token, context.Work.CancellationToken);
            Assert.Equal(2, context.Repository.ReadCalls);
            Assert.Equal(context.MemberId, context.Authorization.MemberId);
        }

        [Fact]
        public async Task Handle_WithOnlyPayers_PreservesItemsAndChangesPayers()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            var existingItem = Assert.Single(expense.Items);
            var otherMember = Guid.NewGuid();

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, null,
                    [new UpdateExpensePayerRequestDto(otherMember, 12.5m)], null), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Same(existingItem, Assert.Single(expense.Items));
            Assert.Equal(otherMember, Assert.Single(result.Data!.Payers).ThreadMemberId);
            Assert.Equal(1, context.Work.Calls);
        }

        [Fact]
        public async Task Handle_WithOnlyItemsAndUnchangedTotal_PreservesPayers()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            var existingPayer = Assert.Single(expense.Payers);

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, null, null,
                    [new UpdateExpenseItemRequest("Lunch", 12.5m, 1m, 1, [context.MemberId])]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Same(existingPayer, Assert.Single(expense.Payers));
            Assert.Equal("Lunch", Assert.Single(result.Data!.Items).Name);
            Assert.Equal(1, context.Work.Calls);
        }

        [Fact]
        public async Task Handle_WithExplicitEmptyCollections_ClearsItemsAndPayers()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, null, [], []), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data!.Items);
            Assert.Empty(result.Data.Payers);
            Assert.Equal(0m, result.Data.TotalOriginalCurrency);
            Assert.Equal(0m, result.Data.TotalThreadCurrency);
            Assert.Equal(1, context.Work.Calls);
        }

        [Fact]
        public async Task Handle_WithInvalidTotals_DoesNotChangeOrSaveExpense()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            var originalUpdatedAt = expense.UpdatedAt;
            var existingItem = Assert.Single(expense.Items);
            var existingPayer = Assert.Single(expense.Payers);

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, "Changed",
                    [new UpdateExpensePayerRequestDto(context.MemberId, 1m)], null), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Dinner", expense.Name.Value);
            Assert.Equal(originalUpdatedAt, expense.UpdatedAt);
            Assert.Same(existingItem, Assert.Single(expense.Items));
            Assert.Same(existingPayer, Assert.Single(expense.Payers));
            Assert.Equal(12.5m, existingPayer.AmountPaidOriginalCurrency.Value);
            Assert.Equal(0, context.Work.Calls);
            Assert.Equal(1, context.Repository.ReadCalls);
        }

        [Theory]
        [InlineData("missing")]
        [InlineData("deleted")]
        [InlineData("different-thread")]
        public async Task Handle_WithUnavailableExpense_ReturnsNotFoundWithoutCheckingPermissions(string unavailableCase)
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            if (unavailableCase == "missing")
                context.Repository.Expense = null;
            if (unavailableCase == "deleted")
                Assert.True(expense.Delete(ExpenseCommandTestContext.Now).IsSuccess);
            var threadId = unavailableCase == "different-thread" ? Guid.NewGuid() : context.ThreadId;

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(threadId, expense.Id, "Changed", null, null), CancellationToken.None);

            Assert.IsType<NotFound>(result.Error);
            Assert.Equal(0, context.Members.Calls);
            Assert.Equal(0, context.Authorization.Calls);
            Assert.Equal(0, context.Work.Calls);
        }

        [Fact]
        public async Task Handle_WhenModificationIsForbidden_DoesNotSave()
        {
            var context = new ExpenseCommandTestContext();
            var expense = context.ExistingExpense();
            context.Authorization.Allowed = false;

            var result = await context.UpdateHandler().Handle(
                new UpdateExpenseCommand(context.ThreadId, expense.Id, "Changed", null, null), CancellationToken.None);

            Assert.IsType<Forbidden>(result.Error);
            Assert.Equal("Dinner", expense.Name.Value);
            Assert.Equal(0, context.Work.Calls);
        }
    }
}
