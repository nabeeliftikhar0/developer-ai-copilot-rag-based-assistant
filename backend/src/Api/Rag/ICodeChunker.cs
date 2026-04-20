namespace Api.Rag;

public interface ICodeChunker
{
    IReadOnlyList<CodeChunk> Chunk(string filePath, string content);
}

