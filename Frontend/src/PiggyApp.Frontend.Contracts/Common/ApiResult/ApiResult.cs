namespace PiggyApp.Frontend.Contracts.Common.ApiResult
{
    public class ApiResult
    {
        public bool IsSuccess { get; }
        public ApiError? ErrorResponse { get; }

        protected ApiResult(bool isSuccess, ApiError? errorResponse = null)
        {
            IsSuccess = isSuccess;
            ErrorResponse = errorResponse;
        }

        public static ApiResult Success() => new(true);

        public static ApiResult Failure(ApiError errorResponse) => new(false, errorResponse);
    }
}
