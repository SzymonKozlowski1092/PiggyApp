using FluentValidation;

namespace PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt
{
    public sealed class ParseExpenseReceiptCommandValidator : AbstractValidator<ParseExpenseReceiptCommand>
    {
        public ParseExpenseReceiptCommandValidator()
        {
            RuleFor(command => command.ThreadId).NotEmpty();

            RuleFor(command => command.ReceiptPhoto)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(photo => photo.Length <= ParseExpenseReceiptCommand.MaxReceiptPhotoBytes)
                .WithMessage("Receipt photo must not exceed 10 MiB.");
        }
    }
}
