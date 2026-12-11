using TrackTask.Application.DTOs.Attachments;

namespace TrackTask.Application.Interfaces.Services;

/// <summary>
/// Application service contract for managing file attachment metadata on tasks.
/// </summary>
public interface IAttachmentService
{
    Task<IReadOnlyList<AttachmentDto>> GetByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<AttachmentDto?> GetByIdAsync(Guid taskId, Guid attachmentId, CancellationToken cancellationToken = default);
    Task<AttachmentDto> AttachMetadataAsync(Guid taskId, CreateAttachmentRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid taskId, Guid attachmentId, Guid currentUserId, CancellationToken cancellationToken = default);
}
