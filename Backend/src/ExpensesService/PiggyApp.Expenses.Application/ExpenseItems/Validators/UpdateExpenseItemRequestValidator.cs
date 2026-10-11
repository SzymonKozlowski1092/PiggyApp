using FluentValidation;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Domain.Constants;

namespace PiggyApp.Expenses.Application.ExpenseItems.Validators
{
    public sealed class UpdateExpenseItemRequestValidator : AbstractValidator<UpdateExpenseItemRequest>
    {
        public UpdateExpenseItemRequestValidator()
        {
            RuleFor(item => item.SplitTypeId)
                .Equal(SplitMethodConstants.EqualId)
                .WithMessage("Only the equal split method is supported.");

            RuleFor(item => item.AllocationThreadMemberIds)
                .NotNull();
        }
    }
}
