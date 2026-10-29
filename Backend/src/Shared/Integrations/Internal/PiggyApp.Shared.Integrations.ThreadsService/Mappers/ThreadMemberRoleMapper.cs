using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMemberRole;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Shared.Integrations.ThreadsService.Mappers
{
    internal static class ThreadMemberRoleMapper
    {
        extension(ThreadMemberRoleDto roleGrpc)
        {
            internal ThreadMemberRoleResponseDto ToApplicationResponse() =>
                new(roleGrpc.Id, roleGrpc.Name);
        }
    }
}
