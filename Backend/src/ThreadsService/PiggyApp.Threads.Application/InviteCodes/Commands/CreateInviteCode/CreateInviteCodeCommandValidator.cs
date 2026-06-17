using FluentValidation;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateInviteCode
{
    public sealed class CreateInviteCodeCommandValidator : AbstractValidator<CreateInviteCodeCommand>
    {
        public CreateInviteCodeCommandValidator()
        {
            RuleFor(p => p.ThreadId)
                .NotEmpty()
                .WithMessage("Thread id is required.");
        }
    }
}
