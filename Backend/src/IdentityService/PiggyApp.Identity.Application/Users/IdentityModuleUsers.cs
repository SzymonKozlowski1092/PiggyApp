using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Users.Queries.GetUserById;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Identity.Application.Users;

internal sealed class IdentityModuleUsers(
    ISender sender, IUserContext userContext, ILogger<IdentityModuleUsers> logger) : IUsersService
{
    public async Task<ApplicationResult> IsUserExistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!userContext.IsAuthenticated)
            return ApplicationResult.Failure(new Unauthorized("Authentication is required."));

        try
        {
            var result = await sender.Send(new GetUserByIdQuery(userId), cancellationToken);
            if (result.IsFailure)
                return ApplicationResult.Failure(result.Error!);

            return result.Data is null
                ? ApplicationResult.Failure(new InternalServerError("User not found"))
                : ApplicationResult.Success();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not look up Identity user {UserId}.", userId);
            return ApplicationResult.Failure(new InternalServerError("Something went wrong"));
        }
    }
}
