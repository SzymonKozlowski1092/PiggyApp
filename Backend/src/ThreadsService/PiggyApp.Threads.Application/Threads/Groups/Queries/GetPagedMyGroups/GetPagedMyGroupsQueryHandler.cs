using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetPagedMyGroups
{
    internal sealed class GetPagedMyGroupsQueryHandler(
        IGroupThreadRepository groupRepository,
        IUserContext userContext,
        IMapper mapper,
        ILogger<GetPagedMyGroupsQueryHandler> logger) :
        IRequestHandler<GetPagedMyGroupsQuery, ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>>
    {
        public async Task<ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>> Handle(GetPagedMyGroupsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {queryName}", nameof(GetPagedMyGroupsQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to get groups");
                return ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>
                    .Failure(new Unauthorized("You do not have permission to perform this operation"));
            }

            var (matchingGroups, totalCount) = await groupRepository.GetAllUserMatchingAsync(
                userContext.UserId.Value,
                request.SearchPhrase,
                request.PageSize,
                request.PageNumber,
                request.SortBy,
                request.SortDirection,
                cancellationToken);

            var groupsDto = mapper.Map<IEnumerable<GroupThreadPreviewResponseDto>>(matchingGroups);

            return ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>
                .Success(new PagedResult<GroupThreadPreviewResponseDto>(
                    groupsDto, 
                    totalCount, 
                    request.PageSize, 
                    request.PageNumber));
        }
    }
}
