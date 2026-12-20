namespace CurrencyAggregator.UserService.Domain.Models
{
    public record UserAccount(Guid Id, string Name, string PasswordHash);
}
