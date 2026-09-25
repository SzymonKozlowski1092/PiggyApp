using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Settlements.Queries.GetSettlementById
{
    public sealed class GetSettlementByIdQueryValidatorTests
    {
        private readonly GetSettlementByIdQueryValidator _validator = new();

        [Fact]
        public void Validate_NonEmptySettlementId_AcceptsQuery()
        {
            Assert.True(_validator.Validate(new GetSettlementByIdQuery(Guid.NewGuid(), Guid.NewGuid())).IsValid);
        }

        [Fact]
        public void Validate_EmptySettlementId_RejectsSettlementId()
        {
            var result = _validator.Validate(new GetSettlementByIdQuery(Guid.NewGuid(), Guid.Empty));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetSettlementByIdQuery.SettlementId));
        }
    }
}
