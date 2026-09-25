using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class Forbidden(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Forbidden";
        public override int Status => 403;
    }
}
