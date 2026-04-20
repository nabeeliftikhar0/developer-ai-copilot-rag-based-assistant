using Api.Storage;
using Api.VectorStore;

namespace Api.Rag;

public sealed class IndexingService
{
    private readonly IFileStorage _storage;
    private readonly ICodeChunker _chunker;
    private readonly IEmbeddingService _embeddings;
    private readonly IVectorStore _store;

    public IndexingService(
        IFileStorage storage,
        ICodeChunker chunker,
        IEmbeddingService embeddings,
        IVectorStore store)
    {
        _storage = storage;
        _chunker = chunker;
        _embeddings = embeddings;
        _store = store;
    }

    public async Task<IndexFilesResult> IndexAsync(
        IReadOnlyList<IFormFile> files,
        CancellationToken cancellationToken)
    {
        var stored = await _storage.SaveAsync(files, cancellationToken);

        var allChunks = new List<CodeChunk>();
        foreach (var f in stored)
        {
            string text = await _storage.ReadTextAsync(f.StoredPath, cancellationToken);
            allChunks.AddRange(_chunker.Chunk(f.OriginalFileName, text));
        }

        var texts = allChunks.Select(c => c.Content).ToList();
        var embeddings = await _embeddings.EmbedManyAsync(texts, cancellationToken);
        await _store.UpsertAsync(allChunks, embeddings, cancellationToken);

        return new IndexFilesResult(stored, allChunks.Count);
    }
}

public sealed record IndexFilesResult(IReadOnlyList<StoredFile> Files, int ChunkCount);

