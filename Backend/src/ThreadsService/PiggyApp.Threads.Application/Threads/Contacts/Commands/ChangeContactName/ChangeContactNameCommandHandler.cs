using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.ChangeContactName
{
    internal sealed class ChangeContactNameCommandHandler(
        IContactThreadRepository contactThreadRepository,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        ILogger<ChangeContactNameCommandHandler> logger) : IRequestHandler<ChangeContactNameCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(
            ChangeContactNameCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName}", nameof(ChangeContactNameCommand));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                return ApplicationResult.Failure(
                    new Unauthorized("User must be authenticated to change a contact name."));
            }

            var contact = await contactThreadRepository.GetByIdAsync(request.ContactThreadId, cancellationToken);
            if (contact is null)
            {
                return ApplicationResult.Failure(
                    new NotFound($"Contact thread with ID {request.ContactThreadId} was not found."));
            }

            var changeNameResult = contact.ChangeCustomName(
                userContext.UserId.Value,
                request.Name,
                dateTimeProvider.UtcNow);
            if (changeNameResult.IsFailure)
            {
                return changeNameResult.ToFailureApplicationResult();
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult.Success();
        }
    }
}
