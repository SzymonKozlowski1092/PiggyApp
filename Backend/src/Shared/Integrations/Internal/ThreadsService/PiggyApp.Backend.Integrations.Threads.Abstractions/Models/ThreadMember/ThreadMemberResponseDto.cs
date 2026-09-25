using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember
{
    public sealed record ThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadMemberRoleResponseDto Role,
        Guid ThreadId);
}
