using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Models.Profiles;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services
{
    public interface IProfileService
    {
        Task<ApplicationResult<ProfilePreviewResponse>> GetProfileByUserIdAsync(string userId, CancellationToken ct = default);
    }
}
