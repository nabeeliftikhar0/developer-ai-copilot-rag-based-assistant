namespace Api.Rag;

public sealed class RagOptions
{
    public string DataDir { get; init; } = ".data";
    public int TopK { get; init; } = 6;
    public int MaxContextChars { get; init; } = 22000;
    public int ChunkChars { get; init; } = 1600;
    public int ChunkOverlapChars { get; init; } = 200;
}

