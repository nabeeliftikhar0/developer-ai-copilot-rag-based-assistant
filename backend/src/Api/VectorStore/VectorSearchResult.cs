using Api.Rag;

namespace Api.VectorStore;

public sealed record VectorSearchResult(CodeChunk Chunk, double Score);

public sealed record VectorSearchFilter(IReadOnlySet<string>? FilePaths = null);

