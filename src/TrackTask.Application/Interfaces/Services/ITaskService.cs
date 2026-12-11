using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Tasks;

namespace TrackTask.Application.Interfaces.Services;

/// <summary>
/// Application service contract for task management within projects.
/// </summary>
public interface ITaskService
{
    Task<PagedResult<TaskSummaryDto>> GetByProjectAsync(Guid projectId, TaskFilterQuery query, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto> CreateAsync(Guid projectId, CreateTaskRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto> UpdateAsync(Guid taskId, UpdateTaskRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto> UpdateStatusAsync(Guid taskId, UpdateTaskStatusRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto> AssignAsync(Guid taskId, AssignTaskRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid taskId, Guid currentUserId, CancellationToken cancellationToken = default);
}
