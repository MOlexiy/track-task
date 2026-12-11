using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Projects;

namespace TrackTask.Application.Interfaces.Services;

/// <summary>
/// Application service contract for engineering project and membership management.
/// </summary>
public interface IProjectService
{
    Task<PagedResult<ProjectSummaryDto>> GetProjectsAsync(ProjectFilterQuery query, CancellationToken cancellationToken = default);
    Task<ProjectDetailsDto?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<ProjectDetailsDto> CreateAsync(CreateProjectRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<ProjectDetailsDto> UpdateAsync(Guid projectId, UpdateProjectRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid projectId, Guid currentUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<ProjectMemberDto> AddMemberAsync(Guid projectId, AddProjectMemberRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<ProjectMemberDto> UpdateMemberRoleAsync(Guid projectId, Guid userId, UpdateProjectMemberRoleRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task RemoveMemberAsync(Guid projectId, Guid userId, Guid currentUserId, CancellationToken cancellationToken = default);
}
