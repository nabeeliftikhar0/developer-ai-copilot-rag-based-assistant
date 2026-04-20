namespace Api.VectorStore;

public sealed class VectorStoreOptions
{
    public string Provider { get; init; } = "InMemory"; // InMemory | Faiss
    public string? FaissIndexPath { get; init; }
}

