using CurrencyAggregator.FinanceService.Domain.Interfaces;
using CurrencyAggregator.FinanceService.Domain.Models;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetUserCurrencies
{
    public class GetUserCurrenciesQueryHandler(ICurrencyRepository repository) : IRequestHandler<GetUserCurrenciesQuery, IReadOnlyList<CurrencyRate>>
    {
        public Task<IReadOnlyList<CurrencyRate>> Handle(GetUserCurrenciesQuery request, CancellationToken ct)
        {
            return repository.GetUserFavoriteCurrenciesAsync(request.UserId, ct);
        }
    }
}
