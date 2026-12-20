using CurrencyAggregator.FinanceService.Domain.Interfaces;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.RemoveFavoriteCurrency
{
    public class RemoveFavoriteCurrencyCommandHandler(ICurrencyRepository repository) : IRequestHandler<RemoveFavoriteCurrencyCommand, bool>
    {
        public Task<bool> Handle(RemoveFavoriteCurrencyCommand request, CancellationToken ct)
        {
            return repository.RemoveFavoriteAsync(request.UserId, request.CurrencyId, ct);
        }
    }
}
