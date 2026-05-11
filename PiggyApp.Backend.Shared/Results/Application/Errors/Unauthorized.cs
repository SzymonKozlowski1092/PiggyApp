using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    public class Unauthorized : ApplicationErrorBase
    {
        public override string Name => "Unauthorized";
        public override int Status => 401;

        public Unauthorized(string message) : base(message) { }
    }
}
