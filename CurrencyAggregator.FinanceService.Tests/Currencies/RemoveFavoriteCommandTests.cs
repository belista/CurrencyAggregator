using CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.RemoveFavoriteCurrency;
using CurrencyAggregator.FinanceService.Domain.Interfaces;

using NSubstitute;

namespace CurrencyAggregator.FinanceService.Tests.Currencies
{
    public class RemoveFavoriteCommandTests
    {
        private readonly ICurrencyRepository _repository = Substitute.For<ICurrencyRepository>();

        [Fact]
        public async Task RemoveFavorite_ExistingFavorite_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            _repository.RemoveFavoriteAsync(userId, 5, Arg.Any<CancellationToken>()).Returns(true);
            var handler = new RemoveFavoriteCurrencyCommandHandler(_repository);

            var result = await handler.Handle(new RemoveFavoriteCurrencyCommand(userId, 5), CancellationToken.None);

            Assert.True(result);
        }
    }
}
