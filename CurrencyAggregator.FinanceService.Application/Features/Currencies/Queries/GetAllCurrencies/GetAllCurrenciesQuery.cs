using CurrencyAggregator.FinanceService.Domain.Models;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetAllCurrencies
{
    public record GetAllCurrenciesQuery : IRequest<IReadOnlyList<CurrencyRate>>;
}
