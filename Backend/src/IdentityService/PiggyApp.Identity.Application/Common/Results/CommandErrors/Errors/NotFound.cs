using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public sealed class NotFound : CommandErrorBase
    {
        public override string Name => "Not found";
        public override int Status => 404;
        
        public NotFound(string message) : base(message) {}
    }
}
