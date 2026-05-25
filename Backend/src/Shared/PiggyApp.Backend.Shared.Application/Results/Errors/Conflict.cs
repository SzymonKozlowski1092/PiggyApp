using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class Conflict : ApplicationErrorBase
    {
        public override string Name => "Conflict";
        public override int Status => 409;

        public Conflict(string message) : base(message) { }
    }
}
