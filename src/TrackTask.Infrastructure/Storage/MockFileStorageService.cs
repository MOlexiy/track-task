using TrackTask.Application.Common.Interfaces;

namespace TrackTask.Infrastructure.Storage;

/// <summary>
/// Mocked file storage provider that generates deterministic storage keys and download URLs
/// without persisting binary payloads to disk or object storage.
/// </summary>
public sealed class MockFileStorageService : IFileStorageService
{
    private const string BaseMockUrl = "https://storage.engtrack.local/mock";

    public Task<string> SaveMockAsync(
        Guid taskId,
        string fileName,
        string contentType,
        long sizeBytes,
        CancellationToken cancellationToken = default)
    {
        var sanitizedName = Path.GetFileName(fileName).Replace(' ', '_');
        var storageKey = $"mock/{taskId:D}/{Guid.NewGuid():D}-{sanitizedName}";
        return Task.FromResult(storageKey);
    }

    public string GetDownloadUrl(string storageKey)
        => $"{BaseMockUrl}/{storageKey.TrimStart('/')}";

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
