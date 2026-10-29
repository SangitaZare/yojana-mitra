using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Application.Permissions;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Api.Controllers;

[ApiController]
[Route("api/permissions")]
[Produces("application/json")]
public class PermissionsController(ISender sender) : ControllerBase
{
    /// <summary>All permissions (for the Admin permission matrix). Needs Users.Manage.</summary>
    [HttpGet]
    [HasPermission(PermissionCodes.UsersManage)]
    [ProducesResponseType<IReadOnlyList<PermissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<PermissionDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetPermissionsQuery(), cancellationToken));
}
