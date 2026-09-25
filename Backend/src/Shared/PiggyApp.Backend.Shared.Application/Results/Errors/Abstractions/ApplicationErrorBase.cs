namespace PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions
{
    public abstract class ApplicationErrorBase(string message) : IApplicationError
    {
        public abstract string Name { get; }
        public abstract int Status { get; }

        public string Message { get; } = message;
    }
}
