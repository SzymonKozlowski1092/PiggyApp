using PiggyApp.Backend.Shared.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Errors
{
    public sealed class Conflict : ApplicationErrorBase
    {
        public override string Name => "Conflict";
        public override int Status => 409;

        public Conflict(string message) : base(message) { }
    }
}
