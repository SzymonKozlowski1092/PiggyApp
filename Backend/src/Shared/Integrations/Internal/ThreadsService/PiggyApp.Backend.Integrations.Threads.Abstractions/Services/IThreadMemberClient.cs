using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services
{
    public interface IThreadMemberClient
    {
        Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
            GetThreadMemberQuery query, string accessToken, CancellationToken ct = default);
    }
}
