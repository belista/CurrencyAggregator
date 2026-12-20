using CurrencyAggregator.UserService.Application.DTOs;
using CurrencyAggregator.UserService.Domain.Exceptions;
using CurrencyAggregator.UserService.Domain.Interfaces;

using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler(IUserRepository userRepository,
                                     IPasswordHasher passwordHasher,
                                     IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<LoginCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken ct)
        {
            var normalizedName = request.Name.Trim().ToLowerInvariant();
            var user = await userRepository.GetByNameAsync(normalizedName, ct);

            if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                throw new AuthException("Invalid username or password.");
            }

            var token = jwtTokenGenerator.GenerateToken(user.Id, user.Name);
            return new AuthResponse(user.Id, user.Name, token);
        }
    }
}
