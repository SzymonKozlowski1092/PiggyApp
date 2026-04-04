using PiggyApp.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Application.Common.Results
{
    public class CommandResult
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public ICommandError? Error { get; init; }

        protected CommandResult(bool isSuccess, ICommandError? error) 
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static CommandResult Success() => new CommandResult(true, null);
        public static CommandResult Failure(ICommandError error) => new CommandResult(false, error);
    }

    public sealed class CommandResult<T> : CommandResult
    {
        public T? Data { get; }

        private CommandResult(bool isSuccess, T? data, ICommandError? error) : 
            base(isSuccess, error)
        {
            Data = data;
        }

        public static CommandResult<T> Success(T data) => new CommandResult<T>(true, data, null);

        public static new CommandResult<T> Failure(ICommandError error) => 
            new CommandResult<T>(false, default, error);
    }
}