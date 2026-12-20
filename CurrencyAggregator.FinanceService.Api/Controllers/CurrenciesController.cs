using CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.ManageFavorites;
using CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.RemoveFavoriteCurrency;
using CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetAllCurrencies;
using CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetUserCurrencies;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.IdentityModel.Tokens.Jwt;

namespace CurrencyAggregator.FinanceService.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CurrenciesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("my")]
        public async Task<IActionResult> GetMyCurrencies(CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var result = await mediator.Send(new GetUserCurrenciesQuery(userId), ct);
            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllCurrencies(CancellationToken ct)
        {
            var result = await mediator.Send(new GetAllCurrenciesQuery(), ct);
            return Ok(result);
        }

        [HttpPost("favorites/{currencyId:int}")]
        public async Task<IActionResult> AddFavorite(int currencyId, CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var added = await mediator.Send(new AddFavoriteCurrencyCommand(userId, currencyId), ct);
            return added ? Ok() : NotFound(new { error = "Currency not found." });
        }

        [HttpDelete("favorites/{currencyId:int}")]
        public async Task<IActionResult> RemoveFavorite(int currencyId, CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var removed = await mediator.Send(new RemoveFavoriteCurrencyCommand(userId, currencyId), ct);
            return removed ? NoContent() : NotFound();
        }

        private Guid GetCurrentUserId()
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? throw new UnauthorizedAccessException("User ID claim is missing.");

            return Guid.Parse(sub);
        }
    }
}
