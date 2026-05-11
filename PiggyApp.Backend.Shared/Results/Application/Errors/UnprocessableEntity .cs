using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    internal class UnprocessableEntity : ApplicationErrorBase
    {
        public override string Name => "Unprocessable Entity";
        public override int Status => 422;

        public UnprocessableEntity(string message) : base(message) { }
    }
}
