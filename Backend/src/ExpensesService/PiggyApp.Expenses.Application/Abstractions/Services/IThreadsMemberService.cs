using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Threads.ThreadMembers.Models;

namespace PiggyApp.Expenses.Application.Abstractions.Services
{
    public interface IThreadsMemberService
    {
        Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
            Guid threadId, Guid profileId, CancellationToken ct);
    }
}
