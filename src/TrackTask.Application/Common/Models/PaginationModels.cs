using System.ComponentModel.DataAnnotations;

namespace TrackTask.Application.Common.Models;

/// <summary>
/// Standard pagination parameters for list endpoints.
/// </summary>
public class PagedRequest
{
    /// <summary>1-based page number.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    /// <summary>Number of items per page (1 to 100).</summary>
    /// <example>20</example>
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}

/// <summary>
/// Generic paginated response envelope returned by collection endpoints.
/// </summary>
/// <typeparam name="T">Type of items in the current page.</typeparam>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount)
{
    /// <summary>Total number of pages available.</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>Indicates whether a next page exists.</summary>
    public bool HasNextPage => Page < TotalPages;

    /// <summary>Indicates whether a previous page exists.</summary>
    public bool HasPreviousPage => Page > 1;
}
