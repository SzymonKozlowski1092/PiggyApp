using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results
{
    public sealed class ApplicationResult<T> : ApplicationResult
    {
        public T? Data { get; }

        private ApplicationResult(bool isSuccess, T? data, IApplicationError? error) :
            base(isSuccess, error)
        {
            Data = data;
        }

        public static ApplicationResult<T> Success(T data) => new ApplicationResult<T>(true, data, null);

        public static new ApplicationResult<T> Failure(IApplicationError error) =>
            new ApplicationResult<T>(false, default, error);
    }
}
 