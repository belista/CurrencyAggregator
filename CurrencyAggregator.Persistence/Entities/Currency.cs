namespace CurrencyAggregator.Persistence.Entities
{
    public class Currency
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Rate { get; set; }

        public ICollection<UserFavoriteCurrency> UserFavorites { get; set; } = [];
    }
}
