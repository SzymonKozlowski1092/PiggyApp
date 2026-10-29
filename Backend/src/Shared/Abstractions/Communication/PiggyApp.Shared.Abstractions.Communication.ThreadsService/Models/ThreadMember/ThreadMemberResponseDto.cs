using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMemberRole;

namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember
{
    public sealed record ThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadMemberRoleResponseDto Role,
        Guid ThreadId);
}
