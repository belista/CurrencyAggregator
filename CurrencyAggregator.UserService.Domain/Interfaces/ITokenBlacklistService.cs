namespace CurrencyAggregator.UserService.Domain.Interfaces
{
    public interface ITokenBlacklistService
    {
        Task RevokeTokenAsync(string jti, DateTime expiresAtUtc, CancellationToken ct);
        Task<bool> IsTokenRevokedAsync(string jti, CancellationToken ct);
    }
}
