namespace Api.Rag;

public sealed record CodeChunk(
    string Id,
    string FilePath,
    int StartLine,
    int EndLine,
    string Content
);

