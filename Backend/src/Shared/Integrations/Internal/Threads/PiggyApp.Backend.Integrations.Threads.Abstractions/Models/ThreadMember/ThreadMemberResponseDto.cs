using PiggyApp.Backend.Integrations.Threads.Abstractions.Models.ThreadMemberRole;

namespace PiggyApp.Backend.Integrations.Threads.Abstractions.Models.ThreadMember
{
    public sealed record ThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadMemberRoleResponseDto Role,
        Guid ThreadId);
}
