using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Login;
using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Logout;
using CurrencyAggregator.UserService.Application.Features.Auth.Commands.Register;
using CurrencyAggregator.UserService.Domain.Exceptions;

using FluentValidation;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.IdentityModel.Tokens.Jwt;

namespace CurrencyAggregator.UserService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCommand command,
            [FromServices] IValidator<RegisterCommand> validator,
            CancellationToken ct)
        {
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));
            }

            try
            {
                var result = await mediator.Send(command, ct);
                return Ok(result);
            }
            catch (AuthException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
        {
            try
            {
                var result = await mediator.Send(command, ct);
                return Ok(result);
            }
            catch (AuthException ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var expClaim = User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (string.IsNullOrEmpty(jti) || !long.TryParse(expClaim, out var expUnix))
            {
                return BadRequest(new { error = "Invalid token claims." });
            }

            var expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(expUnix).UtcDateTime;
            await mediator.Send(new LogoutCommand(jti, expiresAtUtc), ct);

            return Ok(new { message = "Successfully logged out." });
        }
    }
}
