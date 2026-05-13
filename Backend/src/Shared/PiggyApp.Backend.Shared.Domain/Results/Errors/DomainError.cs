namespace PiggyApp.Backend.Shared.Application.Domain.Results.Errors
{
    public sealed record DomainError(
        string Code,
        string Message,
        DomainErrorType Type = DomainErrorType.BusinessRule);
}
