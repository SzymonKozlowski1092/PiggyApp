using MediatR;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;

internal sealed class GetThreadParticipantsQueryHandler(
    IThreadRepository threadRepository,
    IThreadAuthorizationService threadAuthorizationService,
    IUserContext userContext)
    : IRequestHandler<GetThreadParticipantsQuery, ApplicationResult<ThreadParticipantsResponseDto>>
{
    public async Task<ApplicationResult<ThreadParticipantsResponseDto>> Handle(
        GetThreadParticipantsQuery request, CancellationToken cancellationToken)
    {
        if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            return ApplicationResult<ThreadParticipantsResponseDto>.Failure(
                new Unauthorized("User must be authenticated to get thread participants."));

        var authorizationResult = await threadAuthorizationService.RequireMembershipAsync(
            request.ThreadId, userContext.UserId.Value, cancellationToken);
        if (authorizationResult.IsFailure)
            return ApplicationResult<ThreadParticipantsResponseDto>.Failure(authorizationResult.Error!);

        var thread = await threadRepository.GetByIdWithAllMembersAsync(request.ThreadId, cancellationToken);
        if (thread is null)
            return ApplicationResult<ThreadParticipantsResponseDto>.Failure(
                new NotFound($"Thread with ID {request.ThreadId} was not found."));

        var members = thread.Members.Select(member => new ThreadParticipantResponseDto(
            member.Id,
            member.DisplayName.Value,
            member.ProfileId,
            member.DeletedAt == null && member.LeftAt == null)).ToList();

        return ApplicationResult<ThreadParticipantsResponseDto>.Success(
            new ThreadParticipantsResponseDto(thread.Id, thread.CurrencyCode.Value, members));
    }
}
