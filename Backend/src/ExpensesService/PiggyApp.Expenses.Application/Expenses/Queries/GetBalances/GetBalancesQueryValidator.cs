using FluentValidation;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;

public sealed class GetBalancesQueryValidator : AbstractValidator<GetBalancesQuery>
{
    public GetBalancesQueryValidator()
    {
        RuleFor(query => query.ThreadId).NotEmpty();
    }
}
