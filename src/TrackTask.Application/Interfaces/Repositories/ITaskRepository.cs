using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Tasks;
using TrackTask.Domain.Entities;

namespace TrackTask.Application.Interfaces.Repositories;

/// <summary>
/// Data access contract for <see cref="TaskItem"/> entities.
/// </summary>
public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, bool includeDetails = false, CancellationToken cancellationToken = default);
    Task<PagedResult<TaskItem>> GetByProjectAsync(Guid projectId, TaskFilterQuery query, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    void Update(TaskItem task);
    void Remove(TaskItem task);
}
