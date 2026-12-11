using System.ComponentModel.DataAnnotations;
using TrackTask.Application.DTOs.Users;

namespace TrackTask.Application.DTOs.Comments;

/// <summary>
/// Represents a single comment on a task.
/// </summary>
public sealed record CommentDto
{
    /// <example>50000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    public Guid TaskId { get; init; }

    /// <example>Checked load case LC-4 — maximum stress is within 92% of allowable limit.</example>
    public string Body { get; init; } = string.Empty;

    public UserSummaryDto Author { get; init; } = null!;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Request payload to add a new comment to a task.
/// </summary>
public sealed record CreateCommentRequest
{
    /// <summary>Comment text (1 to 4000 characters).</summary>
    /// <example>Please verify weld detail W-12 before issuing Rev.B to fabrication.</example>
    [Required, StringLength(4000, MinimumLength = 1)]
    public string Body { get; init; } = string.Empty;
}

/// <summary>
/// Request payload to edit an existing comment.
/// </summary>
public sealed record UpdateCommentRequest
{
    /// <summary>Updated comment text (1 to 4000 characters).</summary>
    /// <example>Verified weld detail W-12 — approved for fabrication.</example>
    [Required, StringLength(4000, MinimumLength = 1)]
    public string Body { get; init; } = string.Empty;
}
