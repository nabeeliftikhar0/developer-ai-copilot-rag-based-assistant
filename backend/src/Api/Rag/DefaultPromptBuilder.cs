using System.Text;
using Api.VectorStore;
using Microsoft.Extensions.Options;

namespace Api.Rag;

public sealed class DefaultPromptBuilder : IPromptBuilder
{
    private readonly RagOptions _options;

    public DefaultPromptBuilder(IOptions<RagOptions> options)
    {
        _options = options.Value;
    }

    public RagPrompt Build(string userQuestion, IReadOnlyList<VectorSearchResult> retrieved)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Context (code excerpts with citations):");

        int remaining = _options.MaxContextChars;
        foreach (var r in retrieved.OrderByDescending(r => r.Score))
        {
            string header = $"[{r.Chunk.FilePath}:{r.Chunk.StartLine}-{r.Chunk.EndLine} | chunk:{r.Chunk.Id} | score:{r.Score:0.000}]";
            string block = $"{header}\n{r.Chunk.Content}\n";

            if (block.Length > remaining) break;
            sb.AppendLine(block);
            remaining -= block.Length;
        }

        string system =
            "You are a developer code assistant.\n" +
            "Answer the user's question using ONLY the provided Context.\n" +
            "If the Context is insufficient, say what additional files/areas are needed.\n" +
            "When you make a claim about code, cite the relevant snippet using its citation header.";

        string user =
            $"{sb}\nUser question:\n{userQuestion}";

        return new RagPrompt(system, user);
    }
}

