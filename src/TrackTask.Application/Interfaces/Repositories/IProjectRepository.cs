using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Projects;
using TrackTask.Domain.Entities;

namespace TrackTask.Application.Interfaces.Repositories;

/// <summary>
/// Data access contract for <see cref="Project"/> and <see cref="ProjectMember"/> entities.
/// </summary>
public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, bool includeMembers = false, CancellationToken cancellationToken = default);
    Task<Project?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<PagedResult<Project>> GetPagedAsync(ProjectFilterQuery query, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    Task<ProjectMember?> GetMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectMember>> GetMembersAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Project project, CancellationToken cancellationToken = default);
    Task AddMemberAsync(ProjectMember member, CancellationToken cancellationToken = default);
    void Update(Project project);
    void Remove(Project project);
    void RemoveMember(ProjectMember member);
}
