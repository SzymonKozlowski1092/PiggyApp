using Grpc.Core;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Integrations.ThreadsService.Parsers;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;
using PiggyApp.Shared.Utils.Infrastructure.Grpc;
using ThreadsService.Grpc.Services;

namespace PiggyApp.Shared.Integrations.ThreadsService.Services
{
    internal sealed class ThreadMemberGrpcClient(
        ThreadMembersGrpc.ThreadMembersGrpcClient membersClient,
        ILogger<ThreadMemberGrpcClient> logger) : IThreadMemberClient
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

                if (!response.TryParse(out var responseDto))
                    return Failure<ThreadMemberResponseDto>(
                        new BadGateway("Response from other service is not processable"));

                return ApplicationResult<ThreadMemberResponseDto>.Success(responseDto!);
            }
            catch (RpcException ex)
            {
                return Failure<ThreadMemberResponseDto>(
                    ex.ToApplicationResult<ThreadMemberResponseDto>().Error!);
            }
            catch(Exception)
            {
                return Failure<ThreadMemberResponseDto>(
                    new InternalServerError("Something went wrong"));
            }
        }

        private ApplicationResult<T> Failure<T>(IApplicationError error)
        {
            logger.LogError("=================================================" +
                            "Wrong response in {serviceName}" +
                            "ERROR: {title}" +
                            "DESCRIPTION: {message}" +
                            "=================================================", 
                nameof(ThreadMemberGrpcClient), error.Name, error.Message);
            return ApplicationResult<T>.Failure(error);
        }
    }
}
