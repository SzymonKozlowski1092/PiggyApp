using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results
{
    public static class DomainResultMapper
    {
        extension(DomainResult domainResult)
        {
            public ApplicationResult ToFailureApplicationResult()
            {
                if (domainResult.IsSuccess)
                {
                    throw new InvalidOperationException(
                        "Cannot map successful DomainResult to failed ApplicationResult.");
                }

                return ApplicationResult.Failure(domainResult.Error!.ToApplicationError());
            }

            public ApplicationResult<T> ToFailureApplicationResult<T>()
            {
                if (domainResult.IsSuccess)
                {
                    throw new InvalidOperationException(
                        "Cannot map successful DomainResult to failed ApplicationResult.");
                }

                return ApplicationResult<T>.Failure(domainResult.Error!.ToApplicationError());
            }
        }

        public static ApplicationResult<T> ToFailureApplicationResult<T>(this DomainResult<T> domainResult)
        {
            if (domainResult.IsSuccess)
            {
                throw new InvalidOperationException(
                    "Cannot map successful DomainResult<T> to failed ApplicationResult<T>.");
            }

            return ApplicationResult<T>.Failure(domainResult.Error!.ToApplicationError());
        }

        public static IApplicationError ToApplicationError(this DomainError domainError)
        {
            return domainError.Type switch
            {
                DomainErrorType.NotFound =>
                    new NotFound(domainError.Message),

                DomainErrorType.Validation =>
                    new UnprocessableEntity(domainError.Message),

                DomainErrorType.BusinessRule =>
                    new UnprocessableEntity(domainError.Message),

                DomainErrorType.Conflict =>
                    new Conflict(domainError.Message),

                DomainErrorType.UnprocessableEntity =>
                    new UnprocessableEntity(domainError.Message),

                DomainErrorType.Forbidden =>
                    new Forbidden(domainError.Message),

                _ =>
                    new InternalServerError(domainError.Message)
            };
        }
    }
}