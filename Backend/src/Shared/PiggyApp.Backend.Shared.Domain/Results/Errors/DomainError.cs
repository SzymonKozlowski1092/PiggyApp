namespace PiggyApp.Backend.Shared.Domain.Results.Errors
{
    public sealed record DomainError(
        string Code,
        string Message,
        DomainErrorType Type = DomainErrorType.BusinessRule);
}
