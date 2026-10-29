using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;

namespace PiggyApp.Shared.Utils.Application.Results
{
    public class ApplicationResult
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public IApplicationError? Error { get; }

        protected ApplicationResult(bool isSuccess, IApplicationError? error) 
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static ApplicationResult Success() => new(true, null);
        public static ApplicationResult Failure(IApplicationError error) => new(false, error);
    }
}