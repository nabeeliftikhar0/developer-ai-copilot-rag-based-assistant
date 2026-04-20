namespace Api.Rag;

public sealed class AzureOpenAIOptions
{
    public string Endpoint { get; init; } = "";
    public string ApiKey { get; init; } = "";
    public string ChatDeployment { get; init; } = "";
    public string EmbeddingDeployment { get; init; } = "";
}

