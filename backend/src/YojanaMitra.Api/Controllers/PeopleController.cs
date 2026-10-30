using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Documents;
using YojanaMitra.Api.Contracts.Households;
using YojanaMitra.Application.Documents.UploadDocument;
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

    /// <summary>Upload a document for this person (multipart/form-data). PDF, JPG or PNG, at most 5 MB.</summary>
    /// <remarks>The real file type is checked from the file's content, not its name.</remarks>
    [HttpPost("{id:int}/documents")]
    [HasPermission(PermissionCodes.DocumentsUpload)]
    [Consumes("multipart/form-data")]
    // Bigger requests are refused before they are read (5 MB file + room for the form fields).
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadRequestBytes)]
    [ProducesResponseType<int>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<int>> UploadDocument(int id, [FromForm] UploadDocumentRequest request, CancellationToken cancellationToken)
    {
        await using var content = request.File?.OpenReadStream() ?? Stream.Null;
        var documentId = await sender.Send(
            new UploadDocumentCommand(id, request.DocumentTypeId, content, request.File?.Length ?? 0), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, documentId);
    }

    private const long MaxUploadRequestBytes = 6 * 1024 * 1024;
}
