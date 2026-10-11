using FluentValidation;
using PiggyApp.Expenses.Application.ExpenseItems.Validators;

namespace PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense
{
    public sealed class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
    {
        public UpdateExpenseCommandValidator()
        {
            RuleForEach(command => command.Items)
                .NotNull()
                .SetValidator(new UpdateExpenseItemRequestValidator());

            RuleForEach(command => command.Payers)
                .NotNull();
        }
    }
}
