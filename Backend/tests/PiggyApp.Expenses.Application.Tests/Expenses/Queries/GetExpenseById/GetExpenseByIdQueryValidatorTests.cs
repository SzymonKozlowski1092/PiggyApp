using PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetExpenseById
{
    public sealed class GetExpenseByIdQueryValidatorTests
    {
        private readonly GetExpenseByIdQueryValidator _validator = new();

        [Fact]
        public void Validate_NonEmptyExpenseId_AcceptsQuery()
        {
            Assert.True(_validator.Validate(new GetExpenseByIdQuery(Guid.NewGuid(), Guid.NewGuid())).IsValid);
        }

        [Fact]
        public void Validate_EmptyExpenseId_RejectsExpenseId()
        {
            var result = _validator.Validate(new GetExpenseByIdQuery(Guid.NewGuid(), Guid.Empty));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetExpenseByIdQuery.ExpenseId));
        }
    }
}
