using PiggyApp.Backend.Shared.Results.Application;
using PiggyApp.Backend.Shared.Results.Application.Errors;
using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;
using PiggyApp.Backend.Shared.Results.Domain;
using PiggyApp.Backend.Shared.Results.Domain.Errors;

namespace PiggyApp.Backend.Shared.Results
{
    public static class DomainResultMapper
    {
        public static ApplicationResult ToFailureApplicationResult(this DomainResult domainResult)
        {
            if (domainResult.IsSuccess)
            {
                throw new InvalidOperationException(
                    "Cannot map successful DomainResult to failed ApplicationResult.");
            }

            return ApplicationResult.Failure(domainResult.Error!.ToApplicationError());
        }

        public static ApplicationResult<T> ToFailureApplicationResult<T>(this DomainResult domainResult)
        {
            if (domainResult.IsSuccess)
            {
                throw new InvalidOperationException(
                    "Cannot map successful DomainResult to failed ApplicationResult.");
            }

            return ApplicationResult<T>.Failure(domainResult.Error!.ToApplicationError());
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
                    new UnknownProblem(domainError.Message)
            };
        }
    }
}