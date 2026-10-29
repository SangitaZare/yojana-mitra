using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Application.Villages;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Api.Controllers;

[ApiController]
[Route("api/villages")]
[Produces("application/json")]
public class VillagesController(ISender sender) : ControllerBase
{
    /// <summary>The villages you work in (Admin: all), for filters and the registration form.</summary>
    [HttpGet]
    [HasPermission(PermissionCodes.VillagersView)]
    [ProducesResponseType<IReadOnlyList<VillageDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<VillageDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetVillagesQuery(), cancellationToken));
}
