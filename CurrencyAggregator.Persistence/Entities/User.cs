namespace CurrencyAggregator.Persistence.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public ICollection<UserFavoriteCurrency> Favorites { get; set; } = [];
    }
}
