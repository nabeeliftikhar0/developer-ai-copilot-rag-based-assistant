using Api.VectorStore;

namespace Api.Rag;

public interface IRetriever
{
    Task<IReadOnlyList<VectorSearchResult>> RetrieveAsync(
        string question,
        VectorSearchFilter? filter,
        CancellationToken cancellationToken);
}

