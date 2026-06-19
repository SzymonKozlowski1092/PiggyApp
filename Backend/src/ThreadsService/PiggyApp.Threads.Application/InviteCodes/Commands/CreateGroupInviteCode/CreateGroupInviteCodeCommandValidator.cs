using FluentValidation;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateGroupInviteCode
{
    public sealed class CreateGroupInviteCodeCommandValidator : AbstractValidator<CreateGroupInviteCodeCommand>
    {
        public CreateGroupInviteCodeCommandValidator()
        {
            RuleFor(command => command.GroupThreadId)
                .NotEmpty()
                .WithMessage("Group thread ID is required.");
        }
    }
}
