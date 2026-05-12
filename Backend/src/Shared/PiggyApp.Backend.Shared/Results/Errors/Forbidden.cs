using PiggyApp.Backend.Shared.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Errors
{
    public class Forbidden : ApplicationErrorBase
    {
        public override string Name => "Forbidden";
        public override int Status => 403;

        public Forbidden(string message) : base(message) { }
    }
}
