using CurrencyAggregator.FinanceService.Domain.Interfaces;
using CurrencyAggregator.FinanceService.Domain.Models;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetAllCurrencies
{
    public class GetAllCurrenciesQueryHandler(ICurrencyRepository repository) : IRequestHandler<GetAllCurrenciesQuery, IReadOnlyList<CurrencyRate>>
    {
        public Task<IReadOnlyList<CurrencyRate>> Handle(GetAllCurrenciesQuery request, CancellationToken ct)
        {
            return repository.GetAllCurrenciesAsync(ct);
        }
    }
}
