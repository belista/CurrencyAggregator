using CurrencyAggregator.UserService.Domain.Models;

namespace CurrencyAggregator.UserService.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> ExistsByNameAsync(string normalizedName, CancellationToken ct);
        Task<UserAccount?> GetByNameAsync(string normalizedName, CancellationToken ct);
        Task AddAsync(UserAccount user, CancellationToken ct);
    }
}