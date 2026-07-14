using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.ExternalDtos.UserProfileService.Profile;

namespace PiggyApp.Threads.Application.Abstractions.Services.GrpcClients
{
    public interface IProfileService
    {
        Task<ApplicationResult<ProfilePreviewResponse>> GetProfileByUserIdAsync(string userId, CancellationToken ct = default);
    }
}
