using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Login;
using CurrencyAggregator.UserService.Domain.Exceptions;
using CurrencyAggregator.UserService.Domain.Interfaces;
using CurrencyAggregator.UserService.Domain.Models;

using NSubstitute;

namespace CurrencyAggregator.UserService.Tests.Auth
{
    public class LoginCommandHandlerTests
    {
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
        private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        private readonly LoginCommandHandler _handler;

        public LoginCommandHandlerTests()
        {
            _handler = new LoginCommandHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
        }

        [Fact]
        public async Task Handle_ValidCredentials_ReturnsAuthResponse()
        {
            var userId = Guid.NewGuid();
            var existingUser = new UserAccount(userId, "ivan", "hashed_pass");
            var command = new LoginCommand("Ivan", "Secret123!");

            _userRepository.GetByNameAsync("ivan", Arg.Any<CancellationToken>()).Returns(existingUser);
            _passwordHasher.Verify("Secret123!", "hashed_pass").Returns(true);
            _jwtTokenGenerator.GenerateToken(userId, "ivan").Returns("valid_jwt");

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.Equal(userId, result.UserId);
            Assert.Equal("ivan", result.Name);
            Assert.Equal("valid_jwt", result.Token);
        }

        [Fact]
        public async Task Handle_UserNotFound_ThrowsAuthDomainException()
        {
            var command = new LoginCommand("unknown", "Secret123!");
            _userRepository.GetByNameAsync("unknown", Arg.Any<CancellationToken>()).Returns((UserAccount?)null);

            await Assert.ThrowsAsync<AuthException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_WrongPassword_ThrowsAuthDomainException()
        {
            var existingUser = new UserAccount(Guid.NewGuid(), "ivan", "hashed_pass");
            var command = new LoginCommand("ivan", "WrongPassword");

            _userRepository.GetByNameAsync("ivan", Arg.Any<CancellationToken>()).Returns(existingUser);
            _passwordHasher.Verify("WrongPassword", "hashed_pass").Returns(false);

            await Assert.ThrowsAsync<AuthException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}
