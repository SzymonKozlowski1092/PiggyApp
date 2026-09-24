using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Services;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetBalances
{
    public sealed class GetBalancesQueryHandler(
        IUserContext userContext,
        IThreadMemberClient threadMemberClient,
        IBalanceCalculator balanceCalculator,
        IMapper mapper,
        ILogger<GetBalancesQueryHandler> logger) 
        : IRequestHandler<GetBalancesQuery, ApplicationResult<List<MemberBalanceResponseDto>>>
    {
        public async Task<ApplicationResult<List<MemberBalanceResponseDto>>> Handle(
            GetBalancesQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling {CommandName}", nameof(GetBalancesQuery));

            if(!userContext.IsAuthenticated || !userContext.UserId.HasValue)
                return Failure(new Unauthorized("The user is not authenticated."));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                userContext.AccessToken!, 
                ct);
            if (threadMemberResult.IsFailure)
                return Failure(new Forbidden("You do not have permission to perform this operation"));

            var balancesResult = await balanceCalculator.GetThreadBalancesAsync(request.ThreadId, ct);

            return ApplicationResult<List<MemberBalanceResponseDto>>.Success(
                mapper.Map<List<MemberBalanceResponseDto>>(balancesResult));
        }

        private ApplicationResult<List<MemberBalanceResponseDto>> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {CommandName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetBalancesQuery),
                error.Name,
                error.Message);
            return ApplicationResult<List<MemberBalanceResponseDto>>.Failure(error);
        }
    }
}
