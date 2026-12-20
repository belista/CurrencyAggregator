using CurrencyAggregator.FinanceService.Domain.Interfaces;

using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.ManageFavorites
{
    public class AddFavoriteCurrencyCommandHandler(ICurrencyRepository repository) : IRequestHandler<AddFavoriteCurrencyCommand, bool>
    {
        public Task<bool> Handle(AddFavoriteCurrencyCommand request, CancellationToken ct)
        {
            return repository.AddFavoriteAsync(request.UserId, request.CurrencyId, ct);
        }
    }
}
