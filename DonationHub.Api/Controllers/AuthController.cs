using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Authentication.Commands.CreateStaff;
using DonationHub.Application.Features.Authentication.Commands.Login;
using DonationHub.Application.Features.Authentication.Commands.Logout;
using DonationHub.Application.Features.Authentication.Commands.RefreshToken;
using DonationHub.Application.Features.Authentication.Commands.Register;
using DonationHub.Application.Features.Authentication.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User ID not found in claims"));
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            RegisterCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (result.IsFailure)
                return result.ToActionResult(HttpContext);
            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh( RefreshTokenCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(LogoutCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                command with { UserId = CurrentUserId },
                cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
        {
            var query = new GetCurrentUserQuery(CurrentUserId);
            var result = await _mediator.Send(query, cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPost("~/api/v1/admin/staff")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateStaff(CreateStaffCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (result.IsFailure)
                return result.ToActionResult(HttpContext);
            return StatusCode(StatusCodes.Status201Created,result.Value);
        }
    }
}
