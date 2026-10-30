using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Contracts.Documents;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Documents.DeleteDocument;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Application.Documents.GetDocumentFile;
using YojanaMitra.Application.Documents.GetDocumentTypes;
using YojanaMitra.Application.Documents.GetVerificationQueue;
using YojanaMitra.Application.Documents.ReviewDocument;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Api.Controllers;

/// <summary>Uploaded documents: view, delete, and the verification queue. Village scope applies everywhere.</summary>
[ApiController]
[Route("api/documents")]
[Produces("application/json")]
public class DocumentsController(ISender sender) : ControllerBase
{
    /// <summary>The kinds of documents (Aadhaar, 7/12 extract, …) with tips on how to get them.</summary>
    [HttpGet("/api/document-types")]
    [HasPermission(PermissionCodes.VillagersView)]
    [ProducesResponseType<IReadOnlyList<DocumentTypeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DocumentTypeDto>>> GetTypes(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetDocumentTypesQuery(), cancellationToken));

    /// <summary>Documents waiting for review, oldest first.</summary>
    [HttpGet("queue")]
    [HasPermission(PermissionCodes.DocumentsVerify)]
    [ProducesResponseType<PagedResult<VerificationQueueItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<VerificationQueueItemDto>>> GetQueue(
        [FromQuery] int? villageId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await sender.Send(new GetVerificationQueueQuery(villageId, page, pageSize), cancellationToken));

    /// <summary>The file itself. Every view is written to the audit log.</summary>
    [HttpGet("{id:int}/file")]
    [HasPermission(PermissionCodes.VillagersView)]
    [Produces("application/pdf", "image/jpeg", "image/png", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFile(int id, CancellationToken cancellationToken)
    {
        var file = await sender.Send(new GetDocumentFileQuery(id), cancellationToken);
        // Private data: no caching on shared devices, and the browser must not guess another type.
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content, file.ContentType);
    }

    /// <summary>Mark a waiting document as verified. Not allowed for your own uploads.</summary>
    [HttpPost("{id:int}/verify")]
    [HasPermission(PermissionCodes.DocumentsVerify)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Verify(int id, CancellationToken cancellationToken)
    {
        await sender.Send(new ReviewDocumentCommand(id, Approve: true, RejectionReason: null), cancellationToken);
        return NoContent();
    }

    /// <summary>Reject a waiting document, with the reason the Sahayak will see.</summary>
    [HttpPost("{id:int}/reject")]
    [HasPermission(PermissionCodes.DocumentsVerify)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(int id, RejectDocumentRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new ReviewDocumentCommand(id, Approve: false, request.Reason), cancellationToken);
        return NoContent();
    }

    /// <summary>Delete a wrong upload (not possible once verified).</summary>
    [HttpDelete("{id:int}")]
    [HasPermission(PermissionCodes.DocumentsUpload)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteDocumentCommand(id), cancellationToken);
        return NoContent();
    }
}
