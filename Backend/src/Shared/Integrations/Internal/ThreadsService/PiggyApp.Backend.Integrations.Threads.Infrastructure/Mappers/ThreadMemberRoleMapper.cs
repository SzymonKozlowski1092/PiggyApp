using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Mappers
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
