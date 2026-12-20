using CurrencyAggregator.UserService.Application.DTOs;

using MediatR;

namespace CurrencyAggregator.UserService.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(string Name, string Password) : IRequest<AuthResponse>;
}
