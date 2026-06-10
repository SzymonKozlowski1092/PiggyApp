namespace PiggyApp.Frontend.Application.Common.Result
{
    public class Result
    {
        public bool IsSuccess { get; }
        public AppError? Error { get; }
        protected Result(bool isSuccess, AppError? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }
        public static Result Success() => new Result(true, null);
        public static Result Failure(AppError error) => new Result(false, error);
    }
}
