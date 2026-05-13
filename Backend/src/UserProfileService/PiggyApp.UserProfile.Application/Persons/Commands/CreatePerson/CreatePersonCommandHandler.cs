using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Persons.Commands.CreatePerson
{
    internal sealed class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, ApplicationResult<PersonResponseDto>>
    {
        public Task<ApplicationResult<PersonResponseDto>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
