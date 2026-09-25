using Grpc.Core;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Parsers;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using ThreadsService.Grpc.Services;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Services;

public class ThreadGrpcClient(
    ThreadsGrpc.ThreadsGrpcClient client,
    ILogger<ThreadGrpcClient> logger) : IThreadClient
{
    public async Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(Guid threadId, string accessToken, CancellationToken ct)
    {
        try
        {
            var headers = new Metadata
            {
                { $"Authorization", $"Bearer {accessToken}" }
            };

            var response = await client.GetThreadPreviewByIdAsync(
                new GetThreadByIdRequest { ThreadId = threadId.ToString("D") },
                headers: headers,
                cancellationToken: ct);

            if (!response.TryParse(out var applicationResponse))
                return Failure<ThreadPreviewResponseDto>(
                    new BadGateway("Invalid response from threads service"));

            return ApplicationResult<ThreadPreviewResponseDto>.Success(applicationResponse!);
        }
        catch (RpcException ex)
        {
            return Failure<ThreadPreviewResponseDto>(
                ex.ToApplicationResult<ThreadPreviewResponseDto>().Error!);
        }
        catch (Exception)
        {
            return Failure<ThreadPreviewResponseDto>(
                new InternalServerError("Something went wrong"));
        }
    }

    public async Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
        Guid threadId, string accessToken, CancellationToken ct)
    {
        try
        {
            var headers = new Metadata
            {
                { $"Authorization", $"Bearer {accessToken}" }
            };

            var response = await client.GetThreadByIdAsync(
                new GetThreadByIdRequest { ThreadId = threadId.ToString("D") },
                headers: headers,
                cancellationToken: ct);

            if (!response.TryParse(out var applicationResponse))
                return Failure<ThreadDetailsResponseDto>(
                    new BadGateway("Invalid response from threads service"));

            return ApplicationResult<ThreadDetailsResponseDto>.Success(applicationResponse!);
        }
        catch (RpcException ex)
        {
            return Failure<ThreadDetailsResponseDto>(
                ex.ToApplicationResult<ThreadDetailsResponseDto>().Error!);
        }
        catch (Exception)
        {
            return Failure<ThreadDetailsResponseDto>(
                new InternalServerError("Something went wrong"));
        }
    }

    public async Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
        Guid threadId, string accessToken, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();
            var headers = new Metadata { { "Authorization", $"Bearer {accessToken}" } };
            var response = await client.GetThreadParticipantsAsync(
                new GetThreadByIdRequest { ThreadId = threadId.ToString("D") },
                headers: headers,
                cancellationToken: ct);

            if (!response.TryParse(threadId, out var applicationResponse))
                return Failure<ThreadParticipantsResponseDto>(
                    new BadGateway("Invalid participants response from threads service"));

            return ApplicationResult<ThreadParticipantsResponseDto>.Success(applicationResponse!);
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled && ct.IsCancellationRequested)
        {
            throw new OperationCanceledException("The participants request was cancelled.", ex, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (RpcException ex)
        {
            return Failure<ThreadParticipantsResponseDto>(
                ex.ToApplicationResult<ThreadParticipantsResponseDto>().Error!);
        }
        catch (Exception)
        {
            return Failure<ThreadParticipantsResponseDto>(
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
