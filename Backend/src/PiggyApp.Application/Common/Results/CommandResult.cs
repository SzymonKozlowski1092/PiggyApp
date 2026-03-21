namespace PiggyApp.Application.Common.Results
{
    public class CommandResult<T>
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public T? Data { get; init; }
        public string? ErrorMessage { get; init; }
        public ErrorType? ErrorType { get; init; }

        public static CommandResult<T> Success(T data) => new()
        {
            IsSuccess = true,
            Data = data,
        };

        public static CommandResult<T> Failure(string errorMessage, ErrorType errorType) => new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType
        };
    }

    public class CommandResult
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public string? ErrorMessage { get; init; }
        public ErrorType? ErrorType { get; init; }

        public static CommandResult Success() => new()
        {
            IsSuccess = true,
        };

        public static CommandResult Failure(string message, ErrorType errorType) => new()
        {
            IsSuccess = false,
            ErrorMessage = message,
            ErrorType = errorType
        };
    }
}
