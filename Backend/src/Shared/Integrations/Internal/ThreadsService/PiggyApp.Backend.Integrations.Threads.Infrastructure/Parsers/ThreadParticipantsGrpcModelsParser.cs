using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Parsers;

internal static class ThreadParticipantsGrpcModelsParser
{
    internal static bool TryParse(
        this ThreadParticipantsResponse response,
        Guid requestedThreadId,
        out ThreadParticipantsResponseDto? result)
    {
        result = null;
        if (!Guid.TryParse(response.ThreadId, out var threadId)
            || threadId == Guid.Empty
            || threadId != requestedThreadId
            || string.IsNullOrWhiteSpace(response.CurrencyCode))
            return false;

        var memberIds = new HashSet<Guid>();
        var members = new List<ThreadParticipantResponseDto>(response.Members.Count);
        foreach (var member in response.Members)
        {
            if (!Guid.TryParse(member.ThreadMemberId, out var memberId)
                || memberId == Guid.Empty
                || !memberIds.Add(memberId))
                return false;

            Guid? profileId = null;
            if (member.HasProfileId)
            {
                if (!Guid.TryParse(member.ProfileId, out var parsedProfileId)
                    || parsedProfileId == Guid.Empty)
                    return false;
                profileId = parsedProfileId;
            }

            members.Add(new ThreadParticipantResponseDto(
                memberId, member.DisplayName, profileId, member.IsActive));
        }

        result = new ThreadParticipantsResponseDto(threadId, response.CurrencyCode, members);
        return true;
    }
}
