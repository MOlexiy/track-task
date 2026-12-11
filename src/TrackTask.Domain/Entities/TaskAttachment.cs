using TrackTask.Domain.Common;

namespace TrackTask.Domain.Entities;

/// <summary>
/// Stores metadata for a file (e.g. CAD blueprint, specification PDF) attached to a task.
/// Physical storage is abstracted and mocked in the infrastructure layer.
/// </summary>
public class TaskAttachment : BaseEntity
{
    public Guid TaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string? Revision { get; set; }
    public string? Description { get; set; }
    public Guid UploadedById { get; set; }
    public DateTimeOffset UploadedAt { get; set; }

    public TaskItem Task { get; set; } = null!;
    public User UploadedBy { get; set; } = null!;
}
