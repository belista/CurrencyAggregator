namespace CurrencyAggregator.UserService.Application.DTOs
{
    public record AuthResponse(Guid UserId, string Name, string Token);
}
