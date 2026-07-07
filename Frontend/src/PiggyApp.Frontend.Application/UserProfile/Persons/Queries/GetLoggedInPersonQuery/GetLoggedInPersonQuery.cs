using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery
{
    public sealed record GetLoggedInPersonQuery : IRequest<Result<PersonResponseDto>>;
}
