using Grpc.Core;
using PiggyApp.Backend.Integrations.Threads.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.Threads.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Integrations.Threads.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using ThreadsService.ThreadMembers.Grpc;

namespace PiggyApp.Backend.Integrations.Threads.Infrastructure.Services
{
    internal sealed class ThreadMemberGrpcClient(
        ThreadMembersGrpc.ThreadMembersGrpcClient membersClient) : IThreadMemberClient
    {
        public async Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
            GetThreadMemberQuery query, string accessToken, CancellationToken ct = default)
        {
            try
            {
                var headers = new Metadata
            {
                { $"Authorization", $"Bearer {accessToken}" }
            };

                var response = await membersClient.GetThreadMemberAsync(
                    new GetThreadMemberRequest
                    {
                        ThreadId = query.ThreadId.ToString(),
                        ProfileId = query.ProfileId.ToString()
                    },
                    headers: headers,
                    cancellationToken: ct);

                if (!Guid.TryParse(response.Id, out var memberId))
                    return ApplicationResult<ThreadMemberResponseDto>.Failure(
                        new InternalServerError("Something went wrong, sorry :("));

                Guid profileId = default;
                if (response.HasProfileId)
                    if (!Guid.TryParse(response.ProfileId, out profileId))
                        return ApplicationResult<ThreadMemberResponseDto>.Failure(
                            new InternalServerError("Something went wrong, sorry :("));

                if(!Guid.TryParse(response.ThreadId, out var threadId))
                    return ApplicationResult<ThreadMemberResponseDto>.Failure(
                        new InternalServerError("Something went wrong, sorry :("));

                return ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                    memberId, 
                    response.DisplayName, 
                    response.HasProfileId ? profileId : null,
                    new ThreadMemberRoleResponseDto(
                        response.Role.Id,
                        response.Role.Name),
                    threadId));
            }
            catch (RpcException ex)
            {
                return ex.ToApplicationResult<ThreadMemberResponseDto>();
            }
            catch(Exception)
            {
                return ApplicationResult<ThreadMemberResponseDto>.Failure(
                    new InternalServerError("Something went wrong"));
            }
        }
    }
}
