using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.ManageFavorites
{
    public record AddFavoriteCurrencyCommand(Guid UserId, int CurrencyId) : IRequest<bool>;
}
