using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Api.Rag;

namespace Api.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _filesDir;

    public LocalFileStorage(IOptions<RagOptions> ragOptions)
    {
        string dataDir = ragOptions.Value.DataDir;
        _filesDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", dataDir, "files");
        Directory.CreateDirectory(_filesDir);
    }

    public async Task<IReadOnlyList<StoredFile>> SaveAsync(IReadOnlyList<IFormFile> files, CancellationToken cancellationToken)
    {
        var stored = new List<StoredFile>(files.Count);

        foreach (var file in files)
        {
            await using var stream = file.OpenReadStream();
            using var sha = SHA256.Create();
            byte[] hash = await sha.ComputeHashAsync(stream, cancellationToken);
            string id = Convert.ToHexString(hash)[..16].ToLowerInvariant();

            string safeName = Path.GetFileName(file.FileName);
            string storedName = $"{id}__{safeName}";
            string storedPath = Path.Combine(_filesDir, storedName);

            stream.Position = 0;
            await using (var outStream = File.Create(storedPath))
            {
                await stream.CopyToAsync(outStream, cancellationToken);
            }

            stored.Add(new StoredFile(id, safeName, storedPath));
        }

        return stored;
    }

    public Task<string> ReadTextAsync(string storedPath, CancellationToken cancellationToken)
        => File.ReadAllTextAsync(storedPath, cancellationToken);
}

