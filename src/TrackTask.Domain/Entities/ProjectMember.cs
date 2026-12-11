using TrackTask.Domain.Enums;

namespace TrackTask.Domain.Entities;

/// <summary>
/// Join entity linking a <see cref="User"/> to a <see cref="Project"/> with an assigned role.
/// Uses a composite primary key (ProjectId, UserId).
/// </summary>
public class ProjectMember
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public ProjectRole Role { get; set; } = ProjectRole.Engineer;
    public DateTimeOffset JoinedAt { get; set; }

    public Project Project { get; set; } = null!;
    public User User { get; set; } = null!;
}
