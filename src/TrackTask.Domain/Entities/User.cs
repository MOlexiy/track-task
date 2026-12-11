using TrackTask.Domain.Common;

namespace TrackTask.Domain.Entities;

/// <summary>
/// Represents an engineering team member who can participate in projects,
/// be assigned tasks, attach files, and post comments.
/// </summary>
public class User : BaseEntity, IAuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
    public ICollection<TaskAttachment> UploadedAttachments { get; set; } = new List<TaskAttachment>();
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
