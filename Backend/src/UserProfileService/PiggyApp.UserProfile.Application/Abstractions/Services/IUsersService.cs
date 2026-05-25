using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.UserProfile.Application.Abstractions.Services
{
    public interface IUsersService
    {
        Task<ApplicationResult> IsUserExistAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
