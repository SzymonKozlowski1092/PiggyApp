using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results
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
}