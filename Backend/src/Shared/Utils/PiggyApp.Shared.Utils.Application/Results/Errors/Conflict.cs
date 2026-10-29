using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;

namespace PiggyApp.Shared.Utils.Application.Results.Errors
{
    public sealed class Conflict(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Conflict";
        public override int Status => 409;
    }
}
