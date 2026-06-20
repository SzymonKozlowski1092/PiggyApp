using PiggyApp.Threads.Application.GroupThreadMembersRoles.Dtos.Responses;

namespace PiggyApp.Threads.Application.GroupThreadsMembers.Dtos.Responses
{
    public sealed record GroupThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadGroupMemberRoleResponseDto Role,
        Guid GroupThreadId);
}
