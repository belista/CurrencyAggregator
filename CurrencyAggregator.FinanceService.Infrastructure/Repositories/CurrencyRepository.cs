using CurrencyAggregator.FinanceService.Domain.Interfaces;
using CurrencyAggregator.FinanceService.Domain.Models;
using CurrencyAggregator.Persistence;
using CurrencyAggregator.Persistence.Entities;

using Microsoft.EntityFrameworkCore;

namespace CurrencyAggregator.FinanceService.Infrastructure.Repositories
{
    public class CurrencyRepository(AppDbContext dbContext) : ICurrencyRepository
    {
        public async Task<IReadOnlyList<CurrencyRate>> GetUserFavoriteCurrenciesAsync(Guid userId, CancellationToken ct)
        {
            return await dbContext.UserFavoriteCurrencies
                .AsNoTracking()
                .Where(uf => uf.UserId == userId)
                .Select(uf => new CurrencyRate(uf.Currency.Id, uf.Currency.Name, uf.Currency.Rate))
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<CurrencyRate>> GetAllCurrenciesAsync(CancellationToken ct)
        {
            return await dbContext.Currencies
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CurrencyRate(c.Id, c.Name, c.Rate))
                .ToListAsync(ct);
        }

        public async Task<bool> AddFavoriteAsync(Guid userId, int currencyId, CancellationToken ct)
        {
            var currencyExists = await dbContext.Currencies.AnyAsync(c => c.Id == currencyId, ct);
            if (!currencyExists)
            {
                return false;
            }

            var alreadyAdded = await dbContext.UserFavoriteCurrencies
                .AnyAsync(uf => uf.UserId == userId && uf.CurrencyId == currencyId, ct);

            if (alreadyAdded)
            {
                return true;
            }

            dbContext.UserFavoriteCurrencies.Add(new UserFavoriteCurrency
            {
                UserId = userId,
                CurrencyId = currencyId
            });

            await dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> RemoveFavoriteAsync(Guid userId, int currencyId, CancellationToken ct)
        {
            var deletedRows = await dbContext.UserFavoriteCurrencies
                .Where(uf => uf.UserId == userId && uf.CurrencyId == currencyId)
                .ExecuteDeleteAsync(ct);

            return deletedRows > 0;
        }
    }
}
