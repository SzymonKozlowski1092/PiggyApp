using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class Conflict(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Conflict";
        public override int Status => 409;
    }
}
