namespace PiggyApp.Backend.Shared.Domain.Results.Errors
{
    public enum DomainErrorType
    {
        Validation,
        BusinessRule,
        NotFound,
        Conflict,
        UnprocessableEntity,
        Forbidden
    }
}
