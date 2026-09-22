using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class NotFound(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Not found";
        public override int Status => 404;
    }
}
