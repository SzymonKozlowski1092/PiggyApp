using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results
{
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
