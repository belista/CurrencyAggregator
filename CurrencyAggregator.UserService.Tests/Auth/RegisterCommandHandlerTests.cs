using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Register;
using CurrencyAggregator.UserService.Domain.Exceptions;
using CurrencyAggregator.UserService.Domain.Interfaces;
using CurrencyAggregator.UserService.Domain.Models;

using NSubstitute;

namespace CurrencyAggregator.UserService.Tests.Auth
{
    public class RegisterCommandHandlerTests
    {
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
        private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        private readonly RegisterCommandHandler _handler;

        public RegisterCommandHandlerTests()
        {
            _handler = new RegisterCommandHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
        }

        [Fact]
        public async Task Handle_ValidNewUser_CreatesUserAndReturnsToken()
        {
            var command = new RegisterCommand("  Ivan  ", "Secret123!");
            _userRepository.ExistsByNameAsync("ivan", Arg.Any<CancellationToken>()).Returns(false);
            _passwordHasher.Hash("Secret123!").Returns("hashed_password");
            _jwtTokenGenerator.GenerateToken(Arg.Any<Guid>(), "ivan").Returns("jwt_token");

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.Equal("ivan", result.Name);
            Assert.Equal("jwt_token", result.Token);
            Assert.NotEqual(Guid.Empty, result.UserId);

            await _userRepository.Received(1).AddAsync(
                Arg.Is<UserAccount>(u => u.Name == "ivan" && u.PasswordHash == "hashed_password"),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_ExistingUser_ThrowsAuthDomainException()
        {
            var command = new RegisterCommand("Ivan", "Secret123!");
            _userRepository.ExistsByNameAsync("ivan", Arg.Any<CancellationToken>()).Returns(true);

            await Assert.ThrowsAsync<AuthException>(() =>
                _handler.Handle(command, CancellationToken.None));

            await _userRepository.DidNotReceive().AddAsync(Arg.Any<UserAccount>(), Arg.Any<CancellationToken>());
        }
    }
}
