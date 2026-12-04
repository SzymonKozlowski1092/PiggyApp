using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Commands.ChangePerson;

public sealed record ChangePersonCommand(string? FirstName, string? LastName, DateOnly? DateOfBirth)
    : IRequest<Result<PersonResponseDto>>;
