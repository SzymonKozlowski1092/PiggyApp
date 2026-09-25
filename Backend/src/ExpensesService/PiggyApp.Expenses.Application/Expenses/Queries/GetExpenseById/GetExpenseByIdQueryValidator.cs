using FluentValidation;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById
{
    public sealed class GetExpenseByIdQueryValidator : AbstractValidator<GetExpenseByIdQuery>
    {
        public GetExpenseByIdQueryValidator()
        {
            RuleFor(query => query.ExpenseId)
                .NotEmpty();
        }
    }
}
