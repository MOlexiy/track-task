using System.ComponentModel.DataAnnotations;
using TrackTask.Application.Common.Models;
using TrackTask.Domain.Enums;

namespace TrackTask.Application.DTOs.Projects;

/// <summary>
/// Compact project item returned in project lists.
/// </summary>
public sealed record ProjectSummaryDto
{
    /// <example>20000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    /// <example>BRG-2026</example>
    public string Code { get; init; } = string.Empty;

    /// <example>Dnipro Cable-Stayed Bridge Retrofit</example>
    public string Name { get; init; } = string.Empty;

    /// <example>Active</example>
    public ProjectStatus Status { get; init; }

    /// <example>4</example>
    public int MemberCount { get; init; }

    /// <example>12</example>
    public int TaskCount { get; init; }

    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Detailed project representation including team members.
/// </summary>
public sealed record ProjectDetailsDto
{
    /// <example>20000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    /// <example>BRG-2026</example>
    public string Code { get; init; } = string.Empty;

    /// <example>Dnipro Cable-Stayed Bridge Retrofit</example>
    public string Name { get; init; } = string.Empty;

    /// <example>Structural reinforcement and seismic sensor upgrade for the north span.</example>
    public string? Description { get; init; }

    /// <example>Active</example>
    public ProjectStatus Status { get; init; }

    public Guid CreatedById { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
    public IReadOnlyList<ProjectMemberDto> Members { get; init; } = Array.Empty<ProjectMemberDto>();
}

/// <summary>
/// Represents a user participating in a project with a specific role.
/// </summary>
public sealed record ProjectMemberDto
{
    /// <example>10000000-0000-0000-0000-000000000001</example>
    public Guid UserId { get; init; }

    /// <example>olena.kovalenko@engtrack.io</example>
    public string Email { get; init; } = string.Empty;

    /// <example>Olena Kovalenko</example>
    public string FullName { get; init; } = string.Empty;

    /// <example>Lead Structural Engineer</example>
    public string? JobTitle { get; init; }

    /// <example>Owner</example>
    public ProjectRole Role { get; init; }

    public DateTimeOffset JoinedAt { get; init; }
}

/// <summary>
/// Request payload to create a new engineering project.
/// </summary>
public sealed record CreateProjectRequest
{
    /// <summary>Unique short project code (2–20 uppercase letters, digits, or hyphens).</summary>
    /// <example>SUB-2026</example>
    [Required, StringLength(20, MinimumLength = 2)]
    public string Code { get; init; } = string.Empty;

    /// <summary>Human-readable project name.</summary>
    /// <example>Substation 110kV Modernization</example>
    [Required, StringLength(200, MinimumLength = 3)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Optional detailed engineering scope description.</summary>
    /// <example>Replacement of switchgear assemblies and protection relay panels.</example>
    [StringLength(2000)]
    public string? Description { get; init; }

    /// <summary>Initial lifecycle status (defaults to Active).</summary>
    public ProjectStatus Status { get; init; } = ProjectStatus.Active;
}

/// <summary>
/// Request payload to update an existing project.
/// </summary>
public sealed record UpdateProjectRequest
{
    /// <example>Substation 110kV Modernization — Phase 2</example>
    [Required, StringLength(200, MinimumLength = 3)]
    public string Name { get; init; } = string.Empty;

    /// <example>Updated scope including SCADA telemetry integration.</example>
    [StringLength(2000)]
    public string? Description { get; init; }

    /// <example>Active</example>
    public ProjectStatus Status { get; init; }
}

/// <summary>
/// Request payload to add a user to a project.
/// </summary>
public sealed record AddProjectMemberRequest
{
    /// <summary>ID of the user to add to the project.</summary>
    /// <example>10000000-0000-0000-0000-000000000002</example>
    [Required]
    public Guid UserId { get; init; }

    /// <summary>Role assigned to the user within the project.</summary>
    /// <example>Engineer</example>
    public ProjectRole Role { get; init; } = ProjectRole.Engineer;
}

/// <summary>
/// Request payload to change an existing project member's role.
/// </summary>
public sealed record UpdateProjectMemberRoleRequest
{
    /// <summary>New role for the member.</summary>
    /// <example>Manager</example>
    [Required]
    public ProjectRole Role { get; init; }
}

/// <summary>
/// Filter and pagination parameters for listing projects.
/// </summary>
public sealed class ProjectFilterQuery : PagedRequest
{
    /// <summary>Filter by project lifecycle status.</summary>
    public ProjectStatus? Status { get; init; }

    /// <summary>Filter projects where the given user is a member.</summary>
    public Guid? MemberUserId { get; init; }

    /// <summary>Optional search string matched against project code or name.</summary>
    /// <example>Bridge</example>
    [MaxLength(100)]
    public string? Search { get; init; }
}
