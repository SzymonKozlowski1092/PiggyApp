using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Persons.Commands.ChangePerson
{
    public sealed record ChangePersonCommand(
        string? FirstName,
        string? LastName,
        DateOnly? DateOfBirth) : IRequest<ApplicationResult<PersonResponseDto>>;
}
