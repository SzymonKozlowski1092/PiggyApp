using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetExpensesByThreadId
{
    public sealed class GetExpensesByThreadIdQueryValidatorTests
    {
        private readonly GetExpensesByThreadIdQueryValidator _validator = new();

        [Fact]
        public void Validate_DefaultQuery_IsValid()
        {
            var query = new GetExpensesByThreadIdQuery(Guid.NewGuid());

            Assert.True(_validator.Validate(query).IsValid);
            Assert.Null(query.Cursor);
            Assert.Equal(20, query.Count);
            Assert.Equal(SortDirection.Descending, query.SortDirection);
        }

        [Theory]
        [InlineData(1, SortDirection.Ascending)]
        [InlineData(100, SortDirection.Descending)]
        public void Validate_ValidPaginationBoundaries_AcceptsQuery(int count, SortDirection direction)
        {
            var query = new GetExpensesByThreadIdQuery(Guid.NewGuid(), Guid.NewGuid(), count, direction);

            Assert.True(_validator.Validate(query).IsValid);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(101)]
        public void Validate_CountOutsideRange_RejectsCount(int count)
        {
            var result = _validator.Validate(new GetExpensesByThreadIdQuery(Guid.NewGuid(), Count: count));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetExpensesByThreadIdQuery.Count));
        }

        [Fact]
        public void Validate_EmptyIdsAndUnknownDirection_RejectsEachInvalidProperty()
        {
            var query = new GetExpensesByThreadIdQuery(Guid.Empty, Guid.Empty, SortDirection: (SortDirection)42);

            var result = _validator.Validate(query);

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetExpensesByThreadIdQuery.ThreadId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetExpensesByThreadIdQuery.Cursor));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetExpensesByThreadIdQuery.SortDirection));
        }
    }
}
