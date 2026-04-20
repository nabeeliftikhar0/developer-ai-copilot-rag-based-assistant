namespace Api.Storage;

public interface IFileStorage
{
    Task<IReadOnlyList<StoredFile>> SaveAsync(IReadOnlyList<IFormFile> files, CancellationToken cancellationToken);
    Task<string> ReadTextAsync(string storedPath, CancellationToken cancellationToken);
}

public sealed record StoredFile(string Id, string OriginalFileName, string StoredPath);

