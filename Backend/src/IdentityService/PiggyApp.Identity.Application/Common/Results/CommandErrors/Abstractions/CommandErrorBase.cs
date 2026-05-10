namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions
{
    public abstract class CommandErrorBase : ICommandError
    {
        public abstract string Name { get; }
        public abstract int Status { get; }

        public string Message { get; init; }

        protected CommandErrorBase(string message)
        {
            Message = message;
        }
    }
}
