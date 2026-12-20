using CurrencyAggregator.UserService.Domain.Interfaces;

using Microsoft.Extensions.Caching.Memory;

namespace CurrencyAggregator.UserService.Infrastructure.Security
{
    public class MemoryTokenBlacklistService(IMemoryCache cache) : ITokenBlacklistService
    {
        private static string GetKey(string jti)
        {
            return $"revoked_jti:{jti}";
        }

        public Task RevokeTokenAsync(string jti, DateTime expiresAtUtc, CancellationToken ct)
        {
            var ttl = expiresAtUtc - DateTime.UtcNow;
            if (ttl > TimeSpan.Zero)
            {
                cache.Set(GetKey(jti), true, ttl);
            }
            return Task.CompletedTask;
        }

        public Task<bool> IsTokenRevokedAsync(string jti, CancellationToken ct)
        {
            return Task.FromResult(cache.TryGetValue(GetKey(jti), out _));
        }
    }
}
