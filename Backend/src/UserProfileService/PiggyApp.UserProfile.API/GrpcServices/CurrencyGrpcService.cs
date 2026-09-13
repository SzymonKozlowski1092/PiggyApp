using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies;
using UserProfile.Currencies.Grpc;

namespace PiggyApp.UserProfile.API.GrpcServices
{
    [Authorize]
    public sealed class CurrencyGrpcService(IMediator mediator) : CurrenciesGrpc.CurrenciesGrpcBase
    {
        public override async Task<GetCurrenciesResponse> GetCurrencies(
            GetCurrenciesRequest request,
            ServerCallContext context)
        {
            var result = await mediator.Send(new GetCurrenciesQuery(request.Codes.ToArray()), context.CancellationToken);
            if (result.IsFailure)
                throw result.ToRpcException();

            var response = new GetCurrenciesResponse();
            response.Currencies.AddRange(result.Data!.Select(currency => new CurrencyResponse
            {
                Code = currency.Code,
                Name = currency.Name,
                Symbol = currency.Symbol ?? string.Empty,
                Precision = currency.Precision
            }));
            return response;
        }
    }
}
