using Microsoft.EntityFrameworkCore;
using TrackTask.Application.Interfaces.Repositories;
using TrackTask.Domain.Entities;
using TrackTask.Infrastructure.Persistence;

namespace TrackTask.Infrastructure.Repositories;

public sealed class AttachmentRepository : IAttachmentRepository
{
    private readonly AppDbContext _dbContext;

    public AttachmentRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _dbContext.TaskAttachments
            .Include(a => a.UploadedBy)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TaskAttachment>> GetByTaskIdAsync(Guid taskId, CancellationToken cancellationToken = default)
        => await _dbContext.TaskAttachments
            .AsNoTracking()
            .Include(a => a.UploadedBy)
            .Where(a => a.TaskId == taskId)
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync(cancellationToken);

    public Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default)
        => _dbContext.TaskAttachments.AddAsync(attachment, cancellationToken).AsTask();

    public void Remove(TaskAttachment attachment) => _dbContext.TaskAttachments.Remove(attachment);
}
