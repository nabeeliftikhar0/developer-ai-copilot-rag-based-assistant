using Api.Rag;

namespace Api.VectorStore;

public interface IVectorStore
{
    Task UpsertAsync(IReadOnlyList<CodeChunk> chunks, IReadOnlyList<float[]> embeddings, CancellationToken cancellationToken);

    Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        VectorSearchFilter? filter,
        CancellationToken cancellationToken);
}

