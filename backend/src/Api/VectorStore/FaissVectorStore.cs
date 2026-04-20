using Api.Rag;

namespace Api.VectorStore;

// Seam for a future persisted FAISS-based implementation.
// For the local MVP, we default to InMemoryVectorStore; this type makes swapping providers a config-only change later.
public sealed class FaissVectorStore : IVectorStore
{
    public Task UpsertAsync(IReadOnlyList<CodeChunk> chunks, IReadOnlyList<float[]> embeddings, CancellationToken cancellationToken)
        => throw new NotSupportedException("FAISS provider not implemented yet. Set VectorStore:Provider=InMemory.");

    public Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        VectorSearchFilter? filter,
        CancellationToken cancellationToken)
        => throw new NotSupportedException("FAISS provider not implemented yet. Set VectorStore:Provider=InMemory.");
}

