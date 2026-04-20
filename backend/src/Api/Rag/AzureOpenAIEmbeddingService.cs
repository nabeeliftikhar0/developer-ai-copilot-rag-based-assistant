using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using System.ClientModel;
using OpenAI.Embeddings;

namespace Api.Rag;

public sealed class AzureOpenAIEmbeddingService : IEmbeddingService
{
    private readonly EmbeddingClient _client;
    private readonly string _deployment;

    public AzureOpenAIEmbeddingService(IOptions<AzureOpenAIOptions> options)
    {
        var o = options.Value;
        _deployment = o.EmbeddingDeployment;

        var credential = new AzureKeyCredential(o.ApiKey);
        var aoai = new AzureOpenAIClient(new Uri(o.Endpoint), credential);
        _client = aoai.GetEmbeddingClient(_deployment);
    }

    public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken)
    {
        var many = await EmbedManyAsync([text], cancellationToken);
        return many[0];
    }

    public async Task<IReadOnlyList<float[]>> EmbedManyAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken)
    {
        if (texts.Count == 0) return [];

        ClientResult<OpenAIEmbeddingCollection> result =
            await _client.GenerateEmbeddingsAsync(texts, options: null, cancellationToken: cancellationToken);

        var vectors = new List<float[]>(result.Value.Count);
        foreach (OpenAIEmbedding embedding in result.Value)
            vectors.Add(embedding.ToFloats().ToArray());

        return vectors;
    }
}

