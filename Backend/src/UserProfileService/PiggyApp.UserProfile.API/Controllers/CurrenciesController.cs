using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies;

namespace PiggyApp.UserProfile.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/currencies")]
    public sealed class CurrenciesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CurrencyCatalogResponseDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetCurrenciesQuery(), cancellationToken);
            if (result.IsFailure)
                return this.ToProblem<IReadOnlyList<CurrencyCatalogResponseDto>>(result.Error!);

            return Ok(result.Data!);
        }
    }
}
