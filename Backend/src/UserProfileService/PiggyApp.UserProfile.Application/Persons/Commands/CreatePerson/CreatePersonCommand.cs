using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Persons.Commands.CreatePerson
{
    public sealed record CreatePersonCommand(
        Guid UserId,
        string FirstName,
        string LastName,
        DateOnly DateOfBirth) : IRequest<ApplicationResult<PersonResponseDto>>;
}
