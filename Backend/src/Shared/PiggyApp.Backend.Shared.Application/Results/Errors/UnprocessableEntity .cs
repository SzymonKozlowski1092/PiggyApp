using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class UnprocessableEntity(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Unprocessable Entity";
        public override int Status => 422;
    }
}
