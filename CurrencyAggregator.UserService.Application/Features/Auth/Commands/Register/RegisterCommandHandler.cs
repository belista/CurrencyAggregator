using CurrencyAggregator.UserService.Application.DTOs;
using CurrencyAggregator.UserService.Domain.Exceptions;
using CurrencyAggregator.UserService.Domain.Interfaces;
using CurrencyAggregator.UserService.Domain.Models;

using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler(IUserRepository userRepository,
                                        IPasswordHasher passwordHasher,
                                        IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<RegisterCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken ct)
        {
            var normalizedName = request.Name.Trim().ToLowerInvariant();

            if (await userRepository.ExistsByNameAsync(normalizedName, ct))
            {
                throw new AuthException($"User '{normalizedName}' already exists.");
            }

            var userId = Guid.NewGuid();
            var passwordHash = passwordHasher.Hash(request.Password);
            var account = new UserAccount(userId, normalizedName, passwordHash);

            await userRepository.AddAsync(account, ct);

            var token = jwtTokenGenerator.GenerateToken(userId, normalizedName);
            return new AuthResponse(userId, normalizedName, token);
        }
    }
}
