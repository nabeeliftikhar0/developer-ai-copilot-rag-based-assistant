using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Api.Rag;

public sealed class SimpleCodeChunker : ICodeChunker
{
    private readonly RagOptions _options;

    public SimpleCodeChunker(IOptions<RagOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyList<CodeChunk> Chunk(string filePath, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return [];

        int chunkSize = Math.Max(200, _options.ChunkChars);
        int overlap = Math.Clamp(_options.ChunkOverlapChars, 0, chunkSize - 1);

        var chunks = new List<CodeChunk>();

        // Keep line mapping for citations.
        var lineStartOffsets = BuildLineStartOffsets(content);

        int start = 0;
        while (start < content.Length)
        {
            int end = Math.Min(content.Length, start + chunkSize);

            // Try to end on a newline boundary for nicer chunks.
            int lastNewline = content.LastIndexOf('\n', end - 1, end - start);
            if (lastNewline > start + 200)
                end = lastNewline + 1;

            string chunkText = content[start..end].TrimEnd();
            if (!string.IsNullOrWhiteSpace(chunkText))
            {
                int startLine = OffsetToLine(lineStartOffsets, start);
                int endLine = OffsetToLine(lineStartOffsets, Math.Max(start, end - 1));

                string id = StableChunkId(filePath, startLine, endLine, chunkText);
                chunks.Add(new CodeChunk(id, filePath, startLine, endLine, chunkText));
            }

            if (end >= content.Length) break;
            start = Math.Max(0, end - overlap);
        }

        return chunks;
    }

    private static int[] BuildLineStartOffsets(string text)
    {
        var starts = new List<int> { 0 };
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n')
                starts.Add(i + 1);
        }
        return starts.ToArray();
    }

    private static int OffsetToLine(int[] lineStarts, int offset)
    {
        int idx = Array.BinarySearch(lineStarts, offset);
        if (idx >= 0) return idx + 1;
        idx = ~idx - 1;
        return Math.Max(1, idx + 1);
    }

    private static string StableChunkId(string filePath, int startLine, int endLine, string content)
    {
        string input = $"{filePath}:{startLine}:{endLine}:{content}";
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        // short id for UX
        return Convert.ToHexString(bytes)[..16].ToLowerInvariant();
    }
}

