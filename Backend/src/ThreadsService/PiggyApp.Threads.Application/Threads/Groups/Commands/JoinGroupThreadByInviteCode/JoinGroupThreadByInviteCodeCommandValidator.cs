using FluentValidation;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinGroupThreadByInviteCode
{
    public sealed class JoinGroupThreadByInviteCodeCommandValidator : AbstractValidator<JoinGroupThreadByInviteCodeCommand>
    {
        public JoinGroupThreadByInviteCodeCommandValidator()
        {
            RuleFor(command => command.InviteCode)
                .NotEmpty()
                .WithMessage("Invite code is required.");
        }
    }
}
