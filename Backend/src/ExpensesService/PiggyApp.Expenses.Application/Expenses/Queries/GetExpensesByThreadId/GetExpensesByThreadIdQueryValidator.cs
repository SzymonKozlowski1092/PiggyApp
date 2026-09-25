using FluentValidation;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId
{
    public sealed class GetExpensesByThreadIdQueryValidator : AbstractValidator<GetExpensesByThreadIdQuery>
    {
        public GetExpensesByThreadIdQueryValidator()
        {
            RuleFor(query => query.ThreadId)
                .NotEmpty();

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
