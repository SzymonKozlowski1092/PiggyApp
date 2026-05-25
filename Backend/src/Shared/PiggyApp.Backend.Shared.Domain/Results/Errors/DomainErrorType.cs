namespace PiggyApp.Backend.Shared.Application.Domain.Results.Errors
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
