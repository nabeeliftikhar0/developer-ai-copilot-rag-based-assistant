using Api.Rag;

namespace Api.VectorStore;

public sealed class InMemoryVectorStore : IVectorStore
{
    private sealed record Entry(CodeChunk Chunk, float[] Vector, double Norm);

    private readonly object _gate = new();
    private readonly Dictionary<string, Entry> _entriesByChunkId = new(StringComparer.Ordinal);

    public Task UpsertAsync(IReadOnlyList<CodeChunk> chunks, IReadOnlyList<float[]> embeddings, CancellationToken cancellationToken)
    {
        if (chunks.Count != embeddings.Count)
            throw new ArgumentException("Chunks and embeddings must have same length.");

        lock (_gate)
        {
            for (int i = 0; i < chunks.Count; i++)
            {
                var vec = embeddings[i];
                _entriesByChunkId[chunks[i].Id] = new Entry(chunks[i], vec, Norm(vec));
            }
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        VectorSearchFilter? filter,
        CancellationToken cancellationToken)
    {
        topK = Math.Clamp(topK, 1, 50);

        double qNorm = Norm(queryEmbedding);
        if (qNorm == 0) return Task.FromResult<IReadOnlyList<VectorSearchResult>>([]);

        List<VectorSearchResult> results;
        lock (_gate)
        {
            results = _entriesByChunkId.Values
                .Where(e => filter?.FilePaths is null || filter.FilePaths.Contains(e.Chunk.FilePath))
                .Select(e => new VectorSearchResult(e.Chunk, Cosine(queryEmbedding, qNorm, e.Vector, e.Norm)))
                .OrderByDescending(r => r.Score)
                .Take(topK)
                .ToList();
        }

        return Task.FromResult<IReadOnlyList<VectorSearchResult>>(results);
    }

    private static double Norm(float[] v)
    {
        double sum = 0;
        for (int i = 0; i < v.Length; i++)
            sum += v[i] * v[i];
        return Math.Sqrt(sum);
    }

    private static double Cosine(float[] a, double aNorm, float[] b, double bNorm)
    {
        if (a.Length != b.Length) return 0;
        if (aNorm == 0 || bNorm == 0) return 0;

        double dot = 0;
        for (int i = 0; i < a.Length; i++)
            dot += a[i] * b[i];
        return dot / (aNorm * bNorm);
    }
}

