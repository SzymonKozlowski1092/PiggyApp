using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Settlements.Queries.GetSettlementsByThreadId
{
    public sealed class GetSettlementsByThreadIdQueryValidatorTests
    {
        private readonly GetSettlementsByThreadIdQueryValidator _validator = new();

        [Fact]
        public void Validate_DefaultQuery_IsValid()
        {
            var query = new GetSettlementsByThreadIdQuery(Guid.NewGuid());

            Assert.True(_validator.Validate(query).IsValid);
            Assert.Null(query.Cursor);
            Assert.Null(query.ThreadMemberId);
            Assert.Equal(20, query.Count);
            Assert.Equal(SortDirection.Descending, query.SortDirection);
        }

        [Theory]
        [InlineData(1, SortDirection.Ascending)]
        [InlineData(100, SortDirection.Descending)]
        public void Validate_ValidPaginationBoundaries_AcceptsQuery(int count, SortDirection direction)
        {
            var query = new GetSettlementsByThreadIdQuery(
                Guid.NewGuid(), Guid.NewGuid(), count, direction, Guid.NewGuid());

            Assert.True(_validator.Validate(query).IsValid);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(101)]
        public void Validate_CountOutsideRange_RejectsCount(int count)
        {
            var result = _validator.Validate(new GetSettlementsByThreadIdQuery(Guid.NewGuid(), Count: count));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementsByThreadIdQuery.Count));
        }

        [Fact]
        public void Validate_EmptyIdsAndUnknownDirection_RejectsEachInvalidProperty()
        {
            var query = new GetSettlementsByThreadIdQuery(
                Guid.Empty, Guid.Empty, SortDirection: (SortDirection)42, ThreadMemberId: Guid.Empty);

            var result = _validator.Validate(query);

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementsByThreadIdQuery.ThreadId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementsByThreadIdQuery.Cursor));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementsByThreadIdQuery.ThreadMemberId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementsByThreadIdQuery.SortDirection));
        }
    }
}
