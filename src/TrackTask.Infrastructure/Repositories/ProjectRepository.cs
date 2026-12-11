using Microsoft.EntityFrameworkCore;
using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Projects;
using TrackTask.Application.Interfaces.Repositories;
using TrackTask.Domain.Entities;
using TrackTask.Infrastructure.Persistence;

namespace TrackTask.Infrastructure.Repositories;

public sealed class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _dbContext;

    public ProjectRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Project?> GetByIdAsync(Guid id, bool includeMembers = false, CancellationToken cancellationToken = default)
    {
        IQueryable<Project> query = _dbContext.Projects;

        if (includeMembers)
        {
            query = query
                .Include(p => p.Members)
                .ThenInclude(m => m.User);
        }

        return query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<Project?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => _dbContext.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Code == code, cancellationToken);

    public async Task<PagedResult<Project>> GetPagedAsync(ProjectFilterQuery query, CancellationToken cancellationToken = default)
    {
        var projects = _dbContext.Projects
            .AsNoTracking()
            .Include(p => p.Members)
            .Include(p => p.Tasks)
            .AsQueryable();

        if (query.Status.HasValue)
        {
            projects = projects.Where(p => p.Status == query.Status.Value);
        }

        if (query.MemberUserId.HasValue)
        {
            projects = projects.Where(p => p.Members.Any(m => m.UserId == query.MemberUserId.Value));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            projects = projects.Where(p => EF.Functions.ILike(p.Name, pattern) || EF.Functions.ILike(p.Code, pattern));
        }

        var totalCount = await projects.CountAsync(cancellationToken);
        var items = await projects
            .OrderByDescending(p => p.UpdatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Project>(items, query.Page, query.PageSize, totalCount);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        => _dbContext.Projects.AnyAsync(p => p.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        => _dbContext.Projects.AnyAsync(p => p.Code == code, cancellationToken);

    public Task<ProjectMember?> GetMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
        => _dbContext.ProjectMembers
            .Include(pm => pm.User)
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<ProjectMember>> GetMembersAsync(Guid projectId, CancellationToken cancellationToken = default)
        => await _dbContext.ProjectMembers
            .AsNoTracking()
            .Include(pm => pm.User)
            .Where(pm => pm.ProjectId == projectId)
            .OrderBy(pm => pm.User.FullName)
            .ToListAsync(cancellationToken);

    public Task AddAsync(Project project, CancellationToken cancellationToken = default)
        => _dbContext.Projects.AddAsync(project, cancellationToken).AsTask();

    public Task AddMemberAsync(ProjectMember member, CancellationToken cancellationToken = default)
        => _dbContext.ProjectMembers.AddAsync(member, cancellationToken).AsTask();

    public void Update(Project project) => _dbContext.Projects.Update(project);

    public void Remove(Project project) => _dbContext.Projects.Remove(project);

    public void RemoveMember(ProjectMember member) => _dbContext.ProjectMembers.Remove(member);
}
