using CurrencyAggregator.FinanceService.Domain.Models;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetUserCurrencies
{
    public record GetUserCurrenciesQuery(Guid UserId) : IRequest<IReadOnlyList<CurrencyRate>>;
}
