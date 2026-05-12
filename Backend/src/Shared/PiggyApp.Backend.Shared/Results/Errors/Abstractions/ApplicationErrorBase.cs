namespace PiggyApp.Backend.Shared.Results.Errors.Abstractions
{
    public abstract class ApplicationErrorBase : IApplicationError
    {
        public abstract string Name { get; }
        public abstract int Status { get; }

        public string Message { get; init; }

        protected ApplicationErrorBase(string message)
        {
            Message = message;
        }
    }
}
