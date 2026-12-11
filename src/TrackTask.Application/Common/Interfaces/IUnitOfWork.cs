namespace TrackTask.Application.Common.Interfaces;

/// <summary>
/// Coordinates atomic persistence across multiple repositories within a single database transaction.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Abstraction for binary file storage (implemented with a mock provider for attachment metadata).
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Generates a deterministic/mocked storage key for an uploaded file.
    /// </summary>
    Task<string> SaveMockAsync(Guid taskId, string fileName, string contentType, long sizeBytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a mocked pre-signed download URL for a stored file key.
    /// </summary>
    string GetDownloadUrl(string storageKey);

    /// <summary>
    /// Deletes a file from storage by its key (no-op in mock implementation).
    /// </summary>
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
