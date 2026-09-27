using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Commands
{
    public sealed class ExpenseCommandValidatorTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(999)]
        public void Validate_WithUnsupportedSplit_RejectsCreateAndUpdate(int splitTypeId)
        {
            var item = new UpdateExpenseItemRequest("Dinner", 10m, 1m, splitTypeId, [Guid.NewGuid()]);

            AssertInvalid([item], null, "Items[0].SplitTypeId");
        }

        [Fact]
        public void Validate_WithNullAllocationMembers_RejectsCreateAndUpdate() =>
            AssertInvalid([new UpdateExpenseItemRequest("Dinner", 10m, 1m, 1, null!)], null,
                "Items[0].AllocationThreadMemberIds");

        [Fact]
        public void Validate_WithNullItem_RejectsCreateAndUpdate() =>
            AssertInvalid([null!], null, "Items[0]");

        [Fact]
        public void Validate_WithNullPayer_RejectsCreateAndUpdate() =>
            AssertInvalid(null, [null!], "Payers[0]");

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Validate_WithOmittedOrEmptyCollections_AllowsCreateAndUpdate(bool useEmptyCollections)
        {
            var create = CreateRequest(useEmptyCollections ? [] : null, useEmptyCollections ? [] : null);
            var update = new UpdateExpenseCommand(create.ThreadId, Guid.NewGuid(), null, create.Payers, create.Items);

            Assert.True(new CreateExpenseCommandValidator().Validate(create).IsValid);
            Assert.True(new UpdateExpenseCommandValidator().Validate(update).IsValid);
        }

        [Fact]
        public void Validate_WithEqualSplit_AllowsCreateAndUpdate()
        {
            var memberId = Guid.NewGuid();
            var create = CreateRequest([new UpdateExpenseItemRequest("Dinner", 10m, 1m, 1, [memberId])],
                [new UpdateExpensePayerRequestDto(memberId, 10m)]);
            var update = new UpdateExpenseCommand(create.ThreadId, Guid.NewGuid(), null, create.Payers, create.Items);

            Assert.True(new CreateExpenseCommandValidator().Validate(create).IsValid);
            Assert.True(new UpdateExpenseCommandValidator().Validate(update).IsValid);
        }

        private static void AssertInvalid(List<UpdateExpenseItemRequest>? items,
            List<UpdateExpensePayerRequestDto>? payers, string propertyName)
        {
            var create = CreateRequest(items, payers);
            var update = new UpdateExpenseCommand(create.ThreadId, Guid.NewGuid(), null, payers, items);

            var createResult = new CreateExpenseCommandValidator().Validate(create);
            var updateResult = new UpdateExpenseCommandValidator().Validate(update);

            Assert.False(createResult.IsValid);
            Assert.False(updateResult.IsValid);
            Assert.Contains(createResult.Errors, error => error.PropertyName == propertyName);
            Assert.Contains(updateResult.Errors, error => error.PropertyName == propertyName);
        }

        private static CreateExpenseCommand CreateRequest(List<UpdateExpenseItemRequest>? items,
            List<UpdateExpensePayerRequestDto>? payers) =>
            new("Dinner", "EUR", ExpenseCommandTestContext.Now, Guid.NewGuid(), Guid.NewGuid(), payers, items);
    }
}
