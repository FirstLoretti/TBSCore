using System.Security.Claims;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TBSCore.Application.Authentication.Login;
using TBSCore.Application.Authentication.Logout;
using TBSCore.Application.Authentication.Refresh;
using TBSCore.Application.Authentication.Register;
using TBSCore.Domain.Entities.Users;
using TBSCore.WebApi.Common;

namespace TBSCore.WebApi.Controllers.Authentication;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request, CancellationToken ct)
    {
        var command = new RegisterUserCommand(request.Name, request.Password);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserRequest request, CancellationToken ct)
    {
        var command = new LoginUserCommand(request.Name, request.Password);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokensRequest request, CancellationToken ct)
    {
        var command = new RefreshTokensCommand(request.AccessToken, request.RefreshToken);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdClaim, out var userId)) return Unauthorized();

        var command = new LogoutUserCommand(new UserId(userId));
        await mediator.Send(command, ct);

        return NoContent();
    }
}