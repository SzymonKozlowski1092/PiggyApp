using FluentValidation;
using PiggyApp.Expenses.Application.ExpenseItems.Validators;

namespace PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense
{
    public sealed class CreateExpenseCommandValidator : AbstractValidator<CreateExpenseCommand>
    {
        public CreateExpenseCommandValidator()
        {
            RuleForEach(command => command.Items)
                .NotNull()
                .SetValidator(new UpdateExpenseItemRequestValidator());

            RuleForEach(command => command.Payers)
                .NotNull();
        }
    }
}
