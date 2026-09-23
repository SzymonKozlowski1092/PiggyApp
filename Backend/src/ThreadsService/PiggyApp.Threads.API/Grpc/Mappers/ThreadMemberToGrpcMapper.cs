using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Threads.API.Grpc.Mappers
{
    internal static class ThreadMemberToGrpcMapper
    {
        extension(ThreadMemberResponseDto dto)
        {
            internal ThreadMemberResponse ToGrpc() => 
                new ThreadMemberResponse()
                {
                    Id = dto.Id.ToString("D"),
                    DisplayName = dto.DisplayName,
                    ProfileId = dto.ProfileId.HasValue 
                        ? dto.ProfileId!.Value.ToString("D") 
                        : null,
                    ThreadId = dto.ThreadId.ToString("D"),
                    Role = dto.Role.ToGrpc()
                };
                
        }
    }
}
