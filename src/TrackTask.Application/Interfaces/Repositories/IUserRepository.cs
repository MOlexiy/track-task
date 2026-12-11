using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Users;
using TrackTask.Domain.Entities;

namespace TrackTask.Application.Interfaces.Repositories;

/// <summary>
/// Data access contract for <see cref="User"/> entities.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<PagedResult<User>> GetPagedAsync(UserFilterQuery query, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
}
