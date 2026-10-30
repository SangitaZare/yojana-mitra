using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Households;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Application.Documents.GetHouseholdDocuments;
using YojanaMitra.Application.Households.AddMember;
using YojanaMitra.Application.Households.DeleteHousehold;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Households.GetHousehold;
using YojanaMitra.Application.Households.GetHouseholds;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Application.Households.RegisterHousehold;
using YojanaMitra.Application.Households.UpdateHousehold;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Api.Controllers;

/// <summary>Families. Users only see families in their own villages (Admin: all villages).</summary>
[ApiController]
[Route("api/households")]
[Produces("application/json")]
public class HouseholdsController(ISender sender) : ControllerBase
{
    /// <summary>Search and page through families.</summary>
    [HttpGet]
    [HasPermission(PermissionCodes.VillagersView)]
    [ProducesResponseType<PagedResult<HouseholdListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<HouseholdListItemDto>>> GetAll(
        [FromQuery] int? villageId, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await sender.Send(new GetHouseholdsQuery(villageId, search, page, pageSize), cancellationToken));

    /// <summary>One family with all members (mobile: last 4 digits only).</summary>
    [HttpGet("{id:int}")]
    [HasPermission(PermissionCodes.VillagersView)]
    [ProducesResponseType<HouseholdDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HouseholdDetailDto>> Get(int id, CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetHouseholdQuery(id), cancellationToken));

    /// <summary>Documents of all family members, newest first.</summary>
    [HttpGet("{id:int}/documents")]
    [HasPermission(PermissionCodes.VillagersView)]
    [ProducesResponseType<IReadOnlyList<PersonDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PersonDocumentDto>>> GetDocuments(int id, CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetHouseholdDocumentsQuery(id), cancellationToken));

    /// <summary>Register a family and its head. Consent is required.</summary>
    [HttpPost]
    [HasPermission(PermissionCodes.VillagersCreate)]
    [ProducesResponseType<RegisteredHouseholdDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RegisteredHouseholdDto>> Register(RegisterHouseholdCommand command, CancellationToken cancellationToken)
    {
        var created = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>Update the family's details (village, ration card, house, cooking fuel, income).</summary>
    [HttpPut("{id:int}")]
    [HasPermission(PermissionCodes.VillagersEdit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, HouseholdDetailsInput household, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateHouseholdCommand(id, household), cancellationToken);
        return NoContent();
    }

    /// <summary>Delete a family (soft delete: hidden, kept for history). Needs Villagers.Delete.</summary>
    [HttpDelete("{id:int}")]
    [HasPermission(PermissionCodes.VillagersDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteHouseholdCommand(id), cancellationToken);
        return NoContent();
    }

    /// <summary>Add a family member. The member's consent is required.</summary>
    [HttpPost("{id:int}/members")]
    [HasPermission(PermissionCodes.VillagersCreate)]
    [ProducesResponseType<int>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> AddMember(int id, AddMemberRequest request, CancellationToken cancellationToken)
    {
        var personId = await sender.Send(
            new AddMemberCommand(id, request.Person, request.RelationToHead, request.Consent), cancellationToken);
        return CreatedAtAction(nameof(Get), new { id }, personId);
    }
}
