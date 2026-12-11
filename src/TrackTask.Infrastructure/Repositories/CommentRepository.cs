using Microsoft.EntityFrameworkCore;
using TrackTask.Application.Common.Models;
using TrackTask.Application.Interfaces.Repositories;
using TrackTask.Domain.Entities;
using TrackTask.Infrastructure.Persistence;

namespace TrackTask.Infrastructure.Repositories;

public sealed class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _dbContext;

    public CommentRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<TaskComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _dbContext.TaskComments
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<PagedResult<TaskComment>> GetByTaskIdAsync(
        Guid taskId,
        PagedRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TaskComments
            .AsNoTracking()
            .Include(c => c.Author)
            .Where(c => c.TaskId == taskId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskComment>(items, pagination.Page, pagination.PageSize, totalCount);
    }

    public Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default)
        => _dbContext.TaskComments.AddAsync(comment, cancellationToken).AsTask();

    public void Update(TaskComment comment) => _dbContext.TaskComments.Update(comment);

    public void Remove(TaskComment comment) => _dbContext.TaskComments.Remove(comment);
}
