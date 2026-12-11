using TrackTask.Domain.Common;

namespace TrackTask.Domain.Entities;

/// <summary>
/// Represents a discussion comment left by a user on a task.
/// </summary>
public class TaskComment : BaseEntity, IAuditableEntity
{
    public Guid TaskId { get; set; }
    public Guid AuthorId { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public TaskItem Task { get; set; } = null!;
    public User Author { get; set; } = null!;
}
