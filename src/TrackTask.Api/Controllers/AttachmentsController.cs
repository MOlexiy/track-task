using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackTask.Application.DTOs.Attachments;

namespace TrackTask.Api.Controllers;

/// <summary>
/// Manages file attachment metadata (e.g. CAD drawings, PDF specifications) on tasks (contract stub).
/// Physical binary upload is mocked; only metadata and mocked storage keys/URLs are persisted.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/tasks/{taskId:guid}/attachments")]
[Produces("application/json")]
public sealed class AttachmentsController : ControllerBase
{
    /// <summary>
    /// Lists all file attachments associated with the specified task.
    /// </summary>
    /// <param name="taskId">Unique identifier of the task.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns attachment metadata ordered by most recently uploaded.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="404">Task was not found.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AttachmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<IReadOnlyList<AttachmentDto>>> GetAttachments(
        [FromRoute] Guid taskId,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IAttachmentService.GetByTaskAsync is not implemented in this contract-only build.");

    /// <summary>
    /// Retrieves metadata and mocked download URL for a single attachment.
    /// </summary>
    /// <param name="taskId">Unique identifier of the parent task.</param>
    /// <param name="attachmentId">Unique identifier of the attachment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns attachment metadata.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="404">Task or attachment was not found.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpGet("{attachmentId:guid}")]
    [ProducesResponseType(typeof(AttachmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<AttachmentDto>> GetAttachmentById(
        [FromRoute] Guid taskId,
        [FromRoute] Guid attachmentId,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IAttachmentService.GetByIdAsync is not implemented in this contract-only build.");

    /// <summary>
    /// Registers metadata for a file attached to a task (physical binary upload is mocked).
    /// </summary>
    /// <param name="taskId">Unique identifier of the target task.</param>
    /// <param name="request">File metadata payload (name, MIME type, size, optional revision and description).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Attachment metadata saved successfully.</response>
    /// <response code="400">Validation failed for the file metadata.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="403">Caller lacks permission to attach files to this task.</response>
    /// <response code="404">Task was not found.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AttachmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<AttachmentDto>> AttachFileMetadata(
        [FromRoute] Guid taskId,
        [FromBody] CreateAttachmentRequest request,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IAttachmentService.AttachMetadataAsync is not implemented in this contract-only build.");

    /// <summary>
    /// Removes an attachment metadata record from a task.
    /// </summary>
    /// <param name="taskId">Unique identifier of the parent task.</param>
    /// <param name="attachmentId">Unique identifier of the attachment to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Attachment deleted successfully.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="403">Caller lacks permission to delete this attachment.</response>
    /// <response code="404">Task or attachment was not found.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpDelete("{attachmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<IActionResult> DeleteAttachment(
        [FromRoute] Guid taskId,
        [FromRoute] Guid attachmentId,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IAttachmentService.DeleteAsync is not implemented in this contract-only build.");
}
