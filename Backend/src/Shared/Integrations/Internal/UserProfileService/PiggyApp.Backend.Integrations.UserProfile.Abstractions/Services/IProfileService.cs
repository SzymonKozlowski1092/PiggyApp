using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Models.Profiles;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services
{
    public interface IProfileService
    {
        Task<ApplicationResult<ProfilePreviewResponse>> GetProfileByUserIdAsync(string userId, CancellationToken ct = default);
    }
}
