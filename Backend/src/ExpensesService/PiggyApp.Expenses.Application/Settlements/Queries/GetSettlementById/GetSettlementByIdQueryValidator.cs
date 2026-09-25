using FluentValidation;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById
{
    public sealed class GetSettlementByIdQueryValidator : AbstractValidator<GetSettlementByIdQuery>
    {
        public GetSettlementByIdQueryValidator()
        {
            RuleFor(query => query.SettlementId)
                .NotEmpty();
        }
    }
}
