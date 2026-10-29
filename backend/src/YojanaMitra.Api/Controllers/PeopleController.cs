using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Households;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Application.Households.RecordConsent;
using YojanaMitra.Application.Households.UpdatePerson;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Api.Controllers;

[ApiController]
[Route("api/people")]
[Produces("application/json")]
public class PeopleController(ISender sender) : ControllerBase
{
    /// <summary>Edit a family member. Leave mobile empty to keep the current number.</summary>
    [HttpPut("{id:int}")]
    [HasPermission(PermissionCodes.VillagersEdit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdatePersonRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdatePersonCommand(id, request.Person, request.RelationToHead), cancellationToken);
        return NoContent();
    }

    /// <summary>Record consent again (earlier records are kept).</summary>
    [HttpPost("{id:int}/consent")]
    [HasPermission(PermissionCodes.VillagersEdit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordConsent(int id, ConsentInput consent, CancellationToken cancellationToken)
    {
        await sender.Send(new RecordConsentCommand(id, consent), cancellationToken);
        return NoContent();
    }
}
