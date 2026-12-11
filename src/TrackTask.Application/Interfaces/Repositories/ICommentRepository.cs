using TrackTask.Application.Common.Models;
using TrackTask.Domain.Entities;

namespace TrackTask.Application.Interfaces.Repositories;

/// <summary>
/// Data access contract for <see cref="TaskComment"/> entities.
/// </summary>
public interface ICommentRepository
{
    Task<TaskComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<TaskComment>> GetByTaskIdAsync(Guid taskId, PagedRequest pagination, CancellationToken cancellationToken = default);
    Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default);
    void Update(TaskComment comment);
    void Remove(TaskComment comment);
}
