using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;

namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services
{
    public interface IThreadMemberClient
    {
        Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
            GetThreadMemberQuery query, string accessToken, CancellationToken ct = default);
    }
}
