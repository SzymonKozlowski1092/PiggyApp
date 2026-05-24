using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Persons.Queries.GetPersonById
{
    public sealed record GetPersonByIdQuery(Guid UserId) : IRequest<ApplicationResult<PersonResponseDto>>;
}
