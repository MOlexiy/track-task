using Microsoft.EntityFrameworkCore;
using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Tasks;
using TrackTask.Application.Interfaces.Repositories;
using TrackTask.Domain.Entities;
using TrackTask.Infrastructure.Persistence;

namespace TrackTask.Infrastructure.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _dbContext;

    public TaskRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<TaskItem?> GetByIdAsync(Guid id, bool includeDetails = false, CancellationToken cancellationToken = default)
    {
        IQueryable<TaskItem> query = _dbContext.Tasks;

        if (includeDetails)
        {
            query = query
                .Include(t => t.Assignee)
                .Include(t => t.CreatedBy)
                .Include(t => t.Attachments)
                .Include(t => t.Comments);
        }

        return query.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<PagedResult<TaskItem>> GetByProjectAsync(
        Guid projectId,
        TaskFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var tasks = _dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Assignee)
            .Include(t => t.Attachments)
            .Include(t => t.Comments)
            .Where(t => t.ProjectId == projectId);

        if (query.Status.HasValue)
        {
            tasks = tasks.Where(t => t.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            tasks = tasks.Where(t => t.Priority == query.Priority.Value);
        }

        if (query.AssigneeId.HasValue)
        {
            tasks = tasks.Where(t => t.AssigneeId == query.AssigneeId.Value);
        }

        if (query.DeadlineBefore.HasValue)
        {
            tasks = tasks.Where(t => t.Deadline != null && t.Deadline <= query.DeadlineBefore.Value);
        }

        if (query.DeadlineAfter.HasValue)
        {
            tasks = tasks.Where(t => t.Deadline != null && t.Deadline >= query.DeadlineAfter.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            tasks = tasks.Where(t =>
                EF.Functions.ILike(t.Title, pattern) ||
                (t.Description != null && EF.Functions.ILike(t.Description, pattern)));
        }

        var totalCount = await tasks.CountAsync(cancellationToken);
        var items = await tasks
            .OrderBy(t => t.Deadline == null)
            .ThenBy(t => t.Deadline)
            .ThenByDescending(t => t.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskItem>(items, query.Page, query.PageSize, totalCount);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        => _dbContext.Tasks.AnyAsync(t => t.Id == id, cancellationToken);

    public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
        => _dbContext.Tasks.AddAsync(task, cancellationToken).AsTask();

    public void Update(TaskItem task) => _dbContext.Tasks.Update(task);

    public void Remove(TaskItem task) => _dbContext.Tasks.Remove(task);
}
