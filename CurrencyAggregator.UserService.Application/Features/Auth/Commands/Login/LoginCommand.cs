using CurrencyAggregator.UserService.Application.DTOs;

using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string Name, string Password) : IRequest<AuthResponse>;
}
