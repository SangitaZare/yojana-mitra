using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Import;
using YojanaMitra.Api.RateLimiting;
using YojanaMitra.Application.Schemes.Import;

namespace YojanaMitra.Api.Controllers;

[ApiController]
[Route("api/import")]
[Produces("application/json")]
[Authorize(Policy = AuthPolicies.ImportClient)]
[EnableRateLimiting(RateLimitPolicies.Auth)]
public class ImportController(ISender sender) : ControllerBase
{
    /// <summary>Import scheme descriptions from the trusted machine client (Basic auth).</summary>
    /// <remarks>New schemes are always inactive and need verification. Verified schemes are never changed. Rules are never imported.</remarks>
    [HttpPost("schemes")]
    [ProducesResponseType<ImportSchemesResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ImportSchemesResult>> ImportSchemes(ImportSchemesRequest request, CancellationToken cancellationToken) =>
        Ok(await sender.Send(new ImportSchemesCommand(request.Schemes), cancellationToken));
}
