using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadType;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadById;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadPreviewById;
using Member = PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses.ThreadMemberResponseDto;
using MembershipQuery = PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember.GetThreadMemberQuery;
using ThreadType = PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses.ThreadTypeResponsePreviewDto;

namespace PiggyApp.Threads.Application.Threads;

internal sealed class ModuleThreadQueries(ISender sender, ILogger<ModuleThreadQueries> logger)
    : IThreadClient, IThreadMemberClient
{
    public Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(Guid threadId, CancellationToken ct) =>
        QueryAsync(new GetThreadPreviewByIdQuery(threadId), ct, thread =>
            ApplicationResult<ThreadPreviewResponseDto>.Success(new(
                thread.Id, thread.Name, thread.CurrencyCode, ToContract(thread.ThreadType), thread.UpdatedAt.ToUniversalTime())));

    public Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(Guid threadId, CancellationToken ct) =>
        QueryAsync(new GetThreadByIdQuery(threadId), ct, thread =>
            ApplicationResult<ThreadDetailsResponseDto>.Success(new(
                thread.Id, thread.Name, thread.CurrencyCode, ToContract(thread.ThreadType),
                thread.UpdatedAt.ToUniversalTime(), thread.Members.Select(ToContract).ToList())));

    public Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
        Guid threadId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (threadId == Guid.Empty)
            return Task.FromResult(ApplicationResult<ThreadParticipantsResponseDto>.Failure(
                new BadRequest("Value of ThreadId was invalid")));

        return QueryAsync(new GetThreadParticipantsQuery(threadId), ct,
            participants => ToParticipantsContract(participants, threadId));
    }

    public Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
        GetThreadMemberQuery query, CancellationToken ct = default) =>
        QueryAsync(new MembershipQuery(query.ThreadId, query.ProfileId), ct, member =>
            ApplicationResult<ThreadMemberResponseDto>.Success(ToContract(member)));

    private static ApplicationResult<ThreadParticipantsResponseDto> ToParticipantsContract(
        Dtos.ThreadParticipantsResponseDto participants, Guid threadId)
    {
        var memberIds = new HashSet<Guid>();
        if (participants.ThreadId != threadId || string.IsNullOrWhiteSpace(participants.CurrencyCode) ||
            participants.Members.Any(member => member.ThreadMemberId == Guid.Empty ||
                !memberIds.Add(member.ThreadMemberId) || member.ProfileId == Guid.Empty))
            return ApplicationResult<ThreadParticipantsResponseDto>.Failure(
                new BadGateway("Invalid participants response from threads service"));

        return ApplicationResult<ThreadParticipantsResponseDto>.Success(new(
            participants.ThreadId, participants.CurrencyCode, participants.Members.ConvertAll(member =>
                new ThreadParticipantResponseDto(member.ThreadMemberId, member.DisplayName, member.ProfileId, member.IsActive))));
    }

    private async Task<ApplicationResult<TContract>> QueryAsync<TResponse, TContract>(
        IRequest<ApplicationResult<TResponse>> query, CancellationToken ct, Func<TResponse, ApplicationResult<TContract>> map)
    {
        ct.ThrowIfCancellationRequested();
        try
        {
            var result = await sender.Send(query, ct);
            return result.IsSuccess ? map(result.Data!) : ApplicationResult<TContract>.Failure(result.Error!);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Threads query {QueryName} failed.", query.GetType().Name);
            return ApplicationResult<TContract>.Failure(new InternalServerError("Something went wrong"));
        }
    }

    private static ThreadTypeResponsePreviewDto ToContract(ThreadType type) => new(type.Id, type.Code, type.Name);

    private static ThreadMemberResponseDto ToContract(Member member) =>
        new(member.Id, member.DisplayName, member.ProfileId, new(member.Role.Id, member.Role.Name), member.ThreadId);
}
