using CurrencyAggregator.UserService.Domain.Interfaces;

using Microsoft.Extensions.Caching.Distributed;

namespace CurrencyAggregator.UserService.Infrastructure.Security
{
    public class RedisTokenBlacklistService(IDistributedCache cache) : ITokenBlacklistService
    {
        public async Task RevokeTokenAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken = default)
        {
            var ttl = expiresAt - DateTime.UtcNow;
            if (ttl <= TimeSpan.Zero)
            {
                return;
            }

            await cache.SetStringAsync(
                $"revoked_token:{jti}",
                "revoked",
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
                cancellationToken);
        }

        public async Task<bool> IsTokenRevokedAsync(string jti, CancellationToken cancellationToken = default)
        {
            var value = await cache.GetStringAsync($"revoked_token:{jti}", cancellationToken);
            return value is not null;
        }
    }
}
