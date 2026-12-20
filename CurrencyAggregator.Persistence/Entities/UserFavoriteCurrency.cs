namespace CurrencyAggregator.Persistence.Entities
{
    public class UserFavoriteCurrency
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public int CurrencyId { get; set; }
        public Currency Currency { get; set; } = null!;
    }
}
