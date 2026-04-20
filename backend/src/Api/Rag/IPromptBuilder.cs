using Api.VectorStore;

namespace Api.Rag;

public interface IPromptBuilder
{
    RagPrompt Build(string userQuestion, IReadOnlyList<VectorSearchResult> retrieved);
}

public sealed record RagPrompt(string System, string User);

