using PiggyApp.Threads.Application.Threads.Dtos;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Threads.API.Grpc.Mappers;

internal static class ThreadParticipantsToGrpcMapper
{
    internal static ThreadParticipantsResponse ToGrpc(this ThreadParticipantsResponseDto dto)
    {
        var response = new ThreadParticipantsResponse
        {
            ThreadId = dto.ThreadId.ToString("D"),
            CurrencyCode = dto.CurrencyCode
        };
        foreach (var member in dto.Members)
        {
            var grpcMember = new ThreadParticipantResponse
            {
                ThreadMemberId = member.ThreadMemberId.ToString("D"),
                DisplayName = member.DisplayName,
                IsActive = member.IsActive
            };
            if (member.ProfileId.HasValue)
                grpcMember.ProfileId = member.ProfileId.Value.ToString("D");
            response.Members.Add(grpcMember);
        }
        return response;
    }
}
