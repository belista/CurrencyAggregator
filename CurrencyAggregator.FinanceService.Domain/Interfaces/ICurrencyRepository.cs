using CurrencyAggregator.FinanceService.Domain.Models;

namespace CurrencyAggregator.FinanceService.Domain.Interfaces
{
    public interface ICurrencyRepository
    {
        Task<IReadOnlyList<CurrencyRate>> GetUserFavoriteCurrenciesAsync(Guid userId, CancellationToken ct);
        Task<IReadOnlyList<CurrencyRate>> GetAllCurrenciesAsync(CancellationToken ct);
        Task<bool> AddFavoriteAsync(Guid userId, int currencyId, CancellationToken ct);
        Task<bool> RemoveFavoriteAsync(Guid userId, int currencyId, CancellationToken ct);
    }
}
