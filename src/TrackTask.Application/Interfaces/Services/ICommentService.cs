using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Comments;

namespace TrackTask.Application.Interfaces.Services;

/// <summary>
/// Application service contract for managing task discussion comments.
/// </summary>
public interface ICommentService
{
    Task<PagedResult<CommentDto>> GetByTaskAsync(Guid taskId, PagedRequest pagination, CancellationToken cancellationToken = default);
    Task<CommentDto> CreateAsync(Guid taskId, CreateCommentRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task<CommentDto> UpdateAsync(Guid taskId, Guid commentId, UpdateCommentRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid taskId, Guid commentId, Guid currentUserId, CancellationToken cancellationToken = default);
}
