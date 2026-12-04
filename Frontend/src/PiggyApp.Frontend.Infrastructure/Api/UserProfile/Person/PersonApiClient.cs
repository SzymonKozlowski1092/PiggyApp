using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Person
{
    internal sealed class PersonApiClient : BaseApiClient, IPersonApiClient
    {
        public PersonApiClient(HttpClient httpClient) : base(httpClient) { }

        public Task<ApiResult<PersonResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default)
            => SendAsync<PersonResponseDto>(HttpMethod.Get, $"persons/{userId}", ct);

        public Task<ApiResult<PersonResponseDto>> CreateAsync(CreatePersonRequestDto request, CancellationToken ct = default)
            => SendAsync<PersonResponseDto, CreatePersonRequestDto>(HttpMethod.Post, $"persons", request, ct);

        public Task<ApiResult<PersonResponseDto>> ChangeAsync(ChangePersonRequestDto request, CancellationToken ct = default)
            => SendAsync<PersonResponseDto, ChangePersonRequestDto>(HttpMethod.Patch, "persons", request, ct);
    }
}
