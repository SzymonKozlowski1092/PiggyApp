using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Backend.Shared.Application.Domain.Results
{
    public class DomainResult
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public DomainError? Error { get; }

        protected DomainResult(bool isSuccess, DomainError? error = null)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static DomainResult Success() => new DomainResult(true);

        public static DomainResult Failure(DomainError error) => new DomainResult(false, error);
    }
}
