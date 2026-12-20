using CurrencyAggregator.FinanceService.Application.Features.Currencies.Commands.ManageFavorites;
using CurrencyAggregator.FinanceService.Domain.Interfaces;

using NSubstitute;

namespace CurrencyAggregator.FinanceService.Tests.Currencies
{
    public class AddFavoriteCommandTests
    {
        private readonly ICurrencyRepository _repository = Substitute.For<ICurrencyRepository>();

        [Fact]
        public async Task AddFavorite_ExistingCurrency_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            _repository.AddFavoriteAsync(userId, 5, Arg.Any<CancellationToken>()).Returns(true);
            var handler = new AddFavoriteCurrencyCommandHandler(_repository);

            var result = await handler.Handle(new AddFavoriteCurrencyCommand(userId, 5), CancellationToken.None);

            Assert.True(result);
        }
    }
}
