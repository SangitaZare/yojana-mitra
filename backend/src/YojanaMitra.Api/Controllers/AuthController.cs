using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Auth;
using YojanaMitra.Api.RateLimiting;
using YojanaMitra.Application.Auth;
using YojanaMitra.Application.Auth.Login;
using YojanaMitra.Application.Auth.Logout;
using YojanaMitra.Application.Auth.Me;
using YojanaMitra.Application.Auth.Refresh;
using YojanaMitra.Application.Common.Exceptions;

namespace YojanaMitra.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Sign in with mobile number and password.</summary>
    /// <remarks>Returns the access token; the refresh token is set as an httpOnly cookie. After 5 wrong passwords the account is locked for 15 minutes.</remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType<AccessTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AccessTokenResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Mobile, request.Password, ClientIp), cancellationToken);
        return TokenResponse(result);
    }

    /// <summary>Get a new access token using the refresh-token cookie. The cookie is rotated (works once).</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Refresh)]
    [ProducesResponseType<AccessTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AccessTokenResponse>> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = RefreshTokenCookie.Read(Request) ?? throw AuthenticationFailedException.InvalidRefreshToken();
        var result = await sender.Send(new RefreshTokenCommand(refreshToken, ClientIp), cancellationToken);
        return TokenResponse(result);
    }

    /// <summary>Sign out: revokes the refresh token and removes the cookie.</summary>
    /// <remarks>Allowed without an access token, so sign-out works even after the access token has expired.</remarks>
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await sender.Send(new LogoutCommand(RefreshTokenCookie.Read(Request)), cancellationToken);
        RefreshTokenCookie.Clear(Response);
        return NoContent();
    }

    /// <summary>The signed-in user: roles, villages, permissions and the menu to show.</summary>
    [HttpGet("me")]
    [ProducesResponseType<CurrentUserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CurrentUserDto>> Me(CancellationToken cancellationToken) =>
        await sender.Send(new GetCurrentUserQuery(User.GetUserId()), cancellationToken);

    private string? ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString();

    private AccessTokenResponse TokenResponse(AuthResult result)
    {
        RefreshTokenCookie.Set(Response, result.RefreshToken, result.RefreshTokenExpiresAtUtc);
        return new AccessTokenResponse(result.AccessToken, result.AccessTokenExpiresAtUtc);
    }
}
