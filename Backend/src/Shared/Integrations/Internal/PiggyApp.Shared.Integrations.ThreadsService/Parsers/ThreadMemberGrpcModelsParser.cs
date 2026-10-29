using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Integrations.ThreadsService.Mappers;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Shared.Integrations.ThreadsService.Parsers
{
    internal static class ThreadMemberGrpcModelsParser
    {
        extension(ThreadMemberResponse memberGrpc)
        {
            public bool TryParse(
                out ThreadMemberResponseDto? validApplicationResponse)
            {
                Guid? profileId = null;

                validApplicationResponse = null;

                if (!Guid.TryParse(memberGrpc.Id, out var id))
                    return false;

                if(memberGrpc.HasProfileId)
                    if (Guid.TryParse(memberGrpc.ProfileId, out var validProfileId))
                        profileId = validProfileId;
                    else
                        return false;

                if (!Guid.TryParse(memberGrpc.ThreadId, out var threadId))
                    return false;

                validApplicationResponse = new ThreadMemberResponseDto(
                    id,
                    memberGrpc.DisplayName,
                    profileId,
                    memberGrpc.Role.ToApplicationResponse(),
                    threadId);

                return true;
            }
        }
    }
}
