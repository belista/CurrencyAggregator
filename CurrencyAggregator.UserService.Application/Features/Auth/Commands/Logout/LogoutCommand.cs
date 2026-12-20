using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Logout
{
    public record LogoutCommand(string Jti, DateTime ExpiresAtUtc) : IRequest;
}
