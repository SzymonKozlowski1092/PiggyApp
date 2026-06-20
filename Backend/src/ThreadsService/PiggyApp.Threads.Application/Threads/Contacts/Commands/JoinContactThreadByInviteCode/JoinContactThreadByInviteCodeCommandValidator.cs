using FluentValidation;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.JoinContactThreadByInviteCode
{
    public sealed class JoinContactThreadByInviteCodeCommandValidator : AbstractValidator<JoinContactThreadByInviteCodeCommand>
    {
        public JoinContactThreadByInviteCodeCommandValidator()
        {
            RuleFor(command => command.InviteCode)
                .NotEmpty()
                .WithMessage("Invite code is required.");
        }
    }
}
