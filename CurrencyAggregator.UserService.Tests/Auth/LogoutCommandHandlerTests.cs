using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Logout;
using CurrencyAggregator.UserService.Domain.Interfaces;

using NSubstitute;

namespace CurrencyAggregator.UserService.Tests.Auth
{
    public class LogoutCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ValidTokenData_CallsRevokeTokenAsync()
        {
            var blacklistService = Substitute.For<ITokenBlacklistService>();
            var handler = new LogoutCommandHandler(blacklistService);
            var jti = Guid.NewGuid().ToString();
            var expiresAt = DateTime.UtcNow.AddMinutes(30);

            await handler.Handle(new LogoutCommand(jti, expiresAt), CancellationToken.None);

            await blacklistService.Received(1).RevokeTokenAsync(jti, expiresAt, Arg.Any<CancellationToken>());
        }
    }
}
