using MediatR;

namespace CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.RemoveFavoriteCurrency
{
    public record RemoveFavoriteCurrencyCommand(Guid UserId, int CurrencyId) : IRequest<bool>;
}
