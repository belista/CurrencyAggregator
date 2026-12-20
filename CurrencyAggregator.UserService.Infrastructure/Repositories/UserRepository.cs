using CurrencyAggregator.Persistence;
using CurrencyAggregator.Persistence.Entities;
using CurrencyAggregator.UserService.Domain.Interfaces;
using CurrencyAggregator.UserService.Domain.Models;

using Microsoft.EntityFrameworkCore;

namespace CurrencyAggregator.UserService.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        public Task<bool> ExistsByNameAsync(string normalizedName, CancellationToken ct)
        {
            return dbContext.Users.AnyAsync(u => u.Name == normalizedName, ct);
        }

        public async Task<UserAccount?> GetByNameAsync(string normalizedName, CancellationToken ct)
        {
            var entity = await dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Name == normalizedName, ct);

            return entity is null ? null : new UserAccount(entity.Id, entity.Name, entity.Password);
        }

        public async Task AddAsync(UserAccount user, CancellationToken ct)
        {
            dbContext.Users.Add(new User
            {
                Id = user.Id,
                Name = user.Name,
                Password = user.PasswordHash
            });

            await dbContext.SaveChangesAsync(ct);
        }
    }
}
