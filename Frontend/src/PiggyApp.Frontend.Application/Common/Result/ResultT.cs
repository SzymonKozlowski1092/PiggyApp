namespace PiggyApp.Frontend.Application.Common.Result
{
    public sealed class Result<T> : Result
    {
        public T? Value { get; }
        private Result(bool isSuccess, T? value, AppError? error) : base(isSuccess, error)
        {
            Value = value;
        }
        public static Result<T> Success(T value) => new Result<T>(true, value, null);
        public static new Result<T> Failure(AppError error) => new Result<T>(false, default, error);
    }
}
