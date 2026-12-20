using CurrencyAggregator.FinanceService.Application.Features.Currencies.Queries.GetUserCurrencies;
using CurrencyAggregator.FinanceService.Domain.Interfaces;
using CurrencyAggregator.FinanceService.Domain.Models;

using NSubstitute;

namespace CurrencyAggregator.FinanceService.Tests.Currencies
{
    public class GetUserCurrenciesQueryHandlerTests
    {
        private readonly ICurrencyRepository _repository = Substitute.For<ICurrencyRepository>();
        private readonly GetUserCurrenciesQueryHandler _handler;

        public GetUserCurrenciesQueryHandlerTests()
        {
            _handler = new GetUserCurrenciesQueryHandler(_repository);
        }

        [Fact]
        public async Task Handle_UserHasFavorites_ReturnsExpectedCurrencies()
        {
            var userId = Guid.NewGuid();
            var expected = new List<CurrencyRate>
        {
            new(1, "Доллар США (USD)", 92.5000m),
            new(2, "Евро (EUR)", 100.1500m)
        };

            _repository.GetUserFavoriteCurrenciesAsync(userId, Arg.Any<CancellationToken>())
                .Returns(expected);

            var result = await _handler.Handle(new GetUserCurrenciesQuery(userId), CancellationToken.None);

            Assert.Equal(2, result.Count);
            Assert.Equal("Доллар США (USD)", result[0].Name);
            Assert.Equal(92.5000m, result[0].Rate);
        }

        [Fact]
        public async Task Handle_UserHasNoFavorites_ReturnsEmptyList()
        {
            var userId = Guid.NewGuid();
            _repository.GetUserFavoriteCurrenciesAsync(userId, Arg.Any<CancellationToken>())
                .Returns(Array.Empty<CurrencyRate>());

            var result = await _handler.Handle(new GetUserCurrenciesQuery(userId), CancellationToken.None);

            Assert.Empty(result);
        }
    }
}
