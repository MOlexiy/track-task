using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Users;

namespace TrackTask.Application.Interfaces.Services;

/// <summary>
/// Application service contract for user lookup and profile retrieval.
/// </summary>
public interface IUserService
{
    Task<UserSummaryDto?> GetCurrentUserAsync(Guid currentUserId, CancellationToken cancellationToken = default);
    Task<UserSummaryDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<UserSummaryDto>> GetUsersAsync(UserFilterQuery query, CancellationToken cancellationToken = default);
}
