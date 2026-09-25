using FluentValidation;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId
{
    public sealed class GetSettlementsByThreadIdQueryValidator : AbstractValidator<GetSettlementsByThreadIdQuery>
    {
        public GetSettlementsByThreadIdQueryValidator()
        {
            RuleFor(query => query.ThreadId)
                .NotEmpty();

            RuleFor(query => query.ThreadMemberId)
                .NotEqual(Guid.Empty)
                .When(query => query.ThreadMemberId.HasValue);

            RuleFor(query => query.Cursor)
                .NotEqual(Guid.Empty)
                .When(query => query.Cursor.HasValue);

            RuleFor(query => query.Count)
                .InclusiveBetween(1, 100)
                .WithMessage("Count must be between 1 and 100");

            RuleFor(query => query.SortDirection)
                .IsInEnum();
        }
    }
}
