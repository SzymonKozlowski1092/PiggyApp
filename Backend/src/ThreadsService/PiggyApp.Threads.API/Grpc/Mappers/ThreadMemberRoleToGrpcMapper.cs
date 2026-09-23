using PiggyApp.Threads.Application.ThreadMembersRoles.Dtos.Responses;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Threads.API.Grpc.Mappers
{
    internal static class ThreadMemberRoleToGrpcMapper
    {
        extension(ThreadMemberRoleResponseDto dto)
        {
            internal ThreadMemberRoleDto ToGrpc() =>
                new ThreadMemberRoleDto()
                {
                    Id = dto.Id,
                    Name = dto.Name
                };
        }
    }
}
