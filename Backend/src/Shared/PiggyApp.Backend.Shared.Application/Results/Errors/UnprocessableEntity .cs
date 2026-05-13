using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    internal class UnprocessableEntity : ApplicationErrorBase
    {
        public override string Name => "Unprocessable Entity";
        public override int Status => 422;

        public UnprocessableEntity(string message) : base(message) { }
    }
}
