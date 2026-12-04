namespace PiggyApp.Identity.Application.Abstractions.Persistence;

public sealed class EmailAlreadyInUseException(Exception innerException)
    : Exception("A user with this email already exists.", innerException);
