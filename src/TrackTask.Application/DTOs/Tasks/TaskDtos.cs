using System.ComponentModel.DataAnnotations;
using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Users;
using TrackTask.Domain.Enums;

namespace TrackTask.Application.DTOs.Tasks;

/// <summary>
/// Compact task representation returned in project task lists and boards.
/// </summary>
public sealed record TaskSummaryDto
{
    /// <example>30000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    public Guid ProjectId { get; init; }

    /// <example>Verify main cable anchorage fatigue calculations</example>
    public string Title { get; init; } = string.Empty;

    /// <example>InProgress</example>
    public TaskItemStatus Status { get; init; }

    /// <example>High</example>
    public TaskPriority Priority { get; init; }

    public UserSummaryDto? Assignee { get; init; }
    public DateTimeOffset? Deadline { get; init; }
    public int AttachmentCount { get; init; }
    public int CommentCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Full task details including description, reporter, and counts.
/// </summary>
public sealed record TaskDetailsDto
{
    /// <example>30000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    public Guid ProjectId { get; init; }

    /// <example>Verify main cable anchorage fatigue calculations</example>
    public string Title { get; init; } = string.Empty;

    /// <example>Run finite-element fatigue check under Eurocode 3 load combinations.</example>
    public string? Description { get; init; }

    public TaskItemStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
    public UserSummaryDto? Assignee { get; init; }
    public UserSummaryDto CreatedBy { get; init; } = null!;
    public DateTimeOffset? Deadline { get; init; }
    public int AttachmentCount { get; init; }
    public int CommentCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Request payload to create a new task within a project.
/// </summary>
public sealed record CreateTaskRequest
{
    /// <summary>Concise task title.</summary>
    /// <example>Prepare foundation reinforcement drawing Rev.B</example>
    [Required, StringLength(300, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    /// <summary>Optional detailed engineering instructions or acceptance criteria.</summary>
    /// <example>Update rebar spacing at pier P3 according to geotechnical report #42.</example>
    [StringLength(4000)]
    public string? Description { get; init; }

    /// <summary>Task priority (defaults to Medium).</summary>
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;

    /// <summary>Optional user ID of the assignee (must be a member of the project).</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Optional UTC deadline in ISO 8601 format.</summary>
    /// <example>2026-06-15T17:00:00Z</example>
    public DateTimeOffset? Deadline { get; init; }
}

/// <summary>
/// Request payload to update all editable fields of a task.
/// </summary>
public sealed record UpdateTaskRequest
{
    /// <example>Prepare foundation reinforcement drawing Rev.C</example>
    [Required, StringLength(300, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; init; }

    public TaskItemStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
    public Guid? AssigneeId { get; init; }
    public DateTimeOffset? Deadline { get; init; }
}

/// <summary>
/// Request payload for a targeted workflow status transition.
/// </summary>
public sealed record UpdateTaskStatusRequest
{
    /// <summary>New workflow status of the task.</summary>
    /// <example>InReview</example>
    [Required]
    public TaskItemStatus Status { get; init; }
}

/// <summary>
/// Request payload to assign or unassign a task.
/// </summary>
public sealed record AssignTaskRequest
{
    /// <summary>User ID to assign the task to, or null to unassign.</summary>
    /// <example>10000000-0000-0000-0000-000000000002</example>
    public Guid? AssigneeId { get; init; }
}

/// <summary>
/// Filter and pagination parameters for listing tasks in a project.
/// </summary>
public sealed class TaskFilterQuery : PagedRequest
{
    /// <summary>Filter by workflow status.</summary>
    public TaskItemStatus? Status { get; init; }

    /// <summary>Filter by priority level.</summary>
    public TaskPriority? Priority { get; init; }

    /// <summary>Filter by assigned user ID.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Return tasks with a deadline on or before this UTC timestamp.</summary>
    public DateTimeOffset? DeadlineBefore { get; init; }

    /// <summary>Return tasks with a deadline on or after this UTC timestamp.</summary>
    public DateTimeOffset? DeadlineAfter { get; init; }

    /// <summary>Optional substring search against task title or description.</summary>
    /// <example>anchorage</example>
    [MaxLength(100)]
    public string? Search { get; init; }
}
