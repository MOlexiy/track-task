using TrackTask.Domain.Entities;

namespace TrackTask.Application.Interfaces.Repositories;

/// <summary>
/// Data access contract for <see cref="TaskAttachment"/> metadata records.
/// </summary>
public interface IAttachmentRepository
{
    Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskAttachment>> GetByTaskIdAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default);
    void Remove(TaskAttachment attachment);
}
