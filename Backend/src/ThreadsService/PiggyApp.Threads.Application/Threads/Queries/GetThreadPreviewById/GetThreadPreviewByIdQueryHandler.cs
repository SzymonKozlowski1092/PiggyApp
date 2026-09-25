using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Repositories;
using Entities = PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.Threads.Queries.GetThreadPreviewById;

internal sealed class GetThreadPreviewByIdQueryHandler(
    IThreadRepository threadRepository,
    IThreadAuthorizationService threadAuthorization,
    IMapper mapper,
    IUserContext userContext,
    ILogger<GetThreadPreviewByIdQueryHandler> logger) : IRequestHandler<GetThreadPreviewByIdQuery,
ApplicationResult<ThreadPreviewResponseDto>>
{
    public async Task<ApplicationResult<ThreadPreviewResponseDto>> Handle(GetThreadPreviewByIdQuery request, CancellationToken ct)
    {
        logger.LogInformation("Handling query: {queryName}", nameof(GetThreadPreviewByIdQuery));

        if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            return Failure<ThreadPreviewResponseDto>(
                new Unauthorized("User is not authenticated"));

        var authorizationResult = await threadAuthorization.RequireMembershipAsync(
                request.ThreadId, userContext.UserId.Value, ct);
        if (authorizationResult.IsFailure)
            return Failure<ThreadPreviewResponseDto>(authorizationResult.Error!);

        var thread = await threadRepository.GetByIdWithMembersAsync(request.ThreadId, ct);

        return thread is not null 
            ? ApplicationResult<ThreadPreviewResponseDto>.Success(
                new ThreadPreviewResponseDto(
                    thread.Id,
                    GetThreadName(thread, userContext.UserId.Value) ?? string.Empty,
                    thread.CurrencyCode.Value,
                    mapper.Map<ThreadTypeResponsePreviewDto>(thread.ThreadType),
                    thread.UpdatedAt))
            : Failure<ThreadPreviewResponseDto>(
                new NotFound($"Not found thread with id: {request.ThreadId}"));
    }

    private static string? GetThreadName(Entities.Thread thread, Guid userId)
    {
        switch (thread)
        {
            case Entities.GroupThread group:
                return group.Name.Value;
            case Entities.ContactThread contact:
            {
                var otherMemberResult = contact.GetOtherMember(userId);
                return otherMemberResult.IsSuccess
                    ? otherMemberResult.Value!.DisplayName.Value
                    : null;
            }
            default:
                return null;
        }
    }

    private ApplicationResult<T> Failure<T>(IApplicationError error)
    {
        logger.LogWarning(
            "=================================\n" + 
            "Error at handling: {queryName}\n" + 
            "Title: {title}\n" + 
            "Description: {message}\n",
            nameof(GetThreadPreviewByIdQuery), error.Name, error.Message);
        return ApplicationResult<T>.Failure(error);
    }
}