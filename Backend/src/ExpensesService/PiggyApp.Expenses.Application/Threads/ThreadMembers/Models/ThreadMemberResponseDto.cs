using PiggyApp.Expenses.Application.Threads.ThreadMemberRole;

namespace PiggyApp.Expenses.Application.Threads.ThreadMembers.Models
{
    public sealed record ThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadMemberRoleResponseDto Role,
        Guid ThreadId);
}
