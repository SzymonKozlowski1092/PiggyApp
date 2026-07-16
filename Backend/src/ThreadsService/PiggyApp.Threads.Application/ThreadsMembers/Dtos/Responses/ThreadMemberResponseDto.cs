using PiggyApp.Threads.Application.ThreadMembersRoles.Dtos.Responses;

namespace PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses
{
    public sealed record ThreadMemberResponseDto(
        Guid Id,
        string DisplayName,
        Guid? ProfileId,
        ThreadMemberRoleResponseDto Role,
        Guid ThreadId);
}
