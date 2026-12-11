using System.ComponentModel.DataAnnotations;
using TrackTask.Application.Common.Models;

namespace TrackTask.Application.DTOs.Users;

/// <summary>
/// Public summary of a user displayed in assignments, comments, and project member lists.
/// </summary>
public sealed record UserSummaryDto
{
    /// <summary>Unique user identifier.</summary>
    /// <example>10000000-0000-0000-0000-000000000001</example>
    public Guid Id { get; init; }

    /// <summary>Work email address.</summary>
    /// <example>olena.kovalenko@engtrack.io</example>
    public string Email { get; init; } = string.Empty;

    /// <summary>Full display name.</summary>
    /// <example>Olena Kovalenko</example>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Engineering specialization or role title.</summary>
    /// <example>Lead Structural Engineer</example>
    public string? JobTitle { get; init; }

    /// <summary>Whether the account is active.</summary>
    /// <example>true</example>
    public bool IsActive { get; init; }
}

/// <summary>
/// Query parameters for searching and paginating users.
/// </summary>
public sealed class UserFilterQuery : PagedRequest
{
    /// <summary>Optional case-insensitive substring match against full name or email.</summary>
    /// <example>olena</example>
    [MaxLength(100)]
    public string? Search { get; init; }

    /// <summary>Filter by active status.</summary>
    /// <example>true</example>
    public bool? IsActive { get; init; }
}
