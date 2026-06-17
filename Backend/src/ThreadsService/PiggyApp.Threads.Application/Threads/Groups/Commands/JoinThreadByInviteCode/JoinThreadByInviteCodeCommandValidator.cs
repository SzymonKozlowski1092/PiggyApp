using FluentValidation;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinThreadByInviteCode
{
    public sealed class JoinThreadByInviteCodeCommandValidator : AbstractValidator<JoinThreadByInviteCodeCommand>
    {
        public JoinThreadByInviteCodeCommandValidator()
        {
            RuleFor(x => x.InviteCode).NotEmpty().WithMessage("Invite code is required");
        }
    }
}
