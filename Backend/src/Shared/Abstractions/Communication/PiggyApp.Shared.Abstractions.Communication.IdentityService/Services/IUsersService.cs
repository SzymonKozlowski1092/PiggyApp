using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;

public interface IUsersService
{
    Task<ApplicationResult> IsUserExistAsync(Guid userId, CancellationToken cancellationToken = default);
}
