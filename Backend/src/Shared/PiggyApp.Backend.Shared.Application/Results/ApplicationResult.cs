using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results
{
    public class ApplicationResult
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public IApplicationError? Error { get; init; }

        protected ApplicationResult(bool isSuccess, IApplicationError? error) 
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static ApplicationResult Success() => new ApplicationResult(true, null);
        public static ApplicationResult Failure(IApplicationError error) => new ApplicationResult(false, error);
    }
}