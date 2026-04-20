using Api.VectorStore;
using Microsoft.Extensions.Options;

namespace Api.Rag;

public sealed class DefaultRetriever : IRetriever
{
    private readonly IEmbeddingService _embeddings;
    private readonly IVectorStore _store;
    private readonly RagOptions _options;

    public DefaultRetriever(
        IEmbeddingService embeddings,
        IVectorStore store,
        IOptions<RagOptions> options)
    {
        _embeddings = embeddings;
        _store = store;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<VectorSearchResult>> RetrieveAsync(
        string question,
        VectorSearchFilter? filter,
        CancellationToken cancellationToken)
    {
        float[] q = await _embeddings.EmbedAsync(question, cancellationToken);
        return await _store.SearchAsync(q, _options.TopK, filter, cancellationToken);
    }
}

