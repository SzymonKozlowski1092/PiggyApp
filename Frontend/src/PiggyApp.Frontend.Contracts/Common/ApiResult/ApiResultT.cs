namespace PiggyApp.Frontend.Contracts.Common.ApiResult
{
    public sealed class ApiResult<T> : ApiResult
    {
        public T? Data { get; }
        private ApiResult(bool isSuccess, T? data = default, ApiError? errorResponse = null)
            : base(isSuccess, errorResponse)
        {
            Data = data;
        }

        public static ApiResult<T> Success(T data) => new(true, data);
        public static new ApiResult<T> Failure(ApiError errorResponse) => new(false, default, errorResponse);
    }
}
