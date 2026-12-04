using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.UserProfile.Person
{
    public interface IPersonApiClient
    {
        Task<ApiResult<PersonResponseDto>> GetByIdAsync(Guid userId, CancellationToken ct = default);
        Task<ApiResult<PersonResponseDto>> CreateAsync(CreatePersonRequestDto request, CancellationToken ct = default);
        Task<ApiResult<PersonResponseDto>> ChangeAsync(ChangePersonRequestDto request, CancellationToken ct = default);
    }
}
