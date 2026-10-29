using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;

namespace PiggyApp.Shared.Utils.Application.Results.Errors
{
    public class Unauthorized(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Unauthorized";
        public override int Status => 401;
    }
}
