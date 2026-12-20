using CurrencyAggregator.UserService.Domain.Interfaces;

using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Logout
{
    public class LogoutCommandHandler(ITokenBlacklistService blacklistService) : IRequestHandler<LogoutCommand>
    {
        public async Task Handle(LogoutCommand request, CancellationToken ct)
        {
            await blacklistService.RevokeTokenAsync(request.Jti, request.ExpiresAtUtc, ct);
        }
    }
}
