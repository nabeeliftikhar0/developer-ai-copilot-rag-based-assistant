using System.ClientModel;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using Api.Chat;

namespace Api.Rag;

public sealed class RagChatService
{
    private readonly IRetriever _retriever;
    private readonly IPromptBuilder _promptBuilder;
    private readonly IChatStore _chatStore;
    private readonly ChatClient _chatClient;

    public RagChatService(
        IRetriever retriever,
        IPromptBuilder promptBuilder,
        IChatStore chatStore,
        IOptions<AzureOpenAIOptions> options)
    {
        _retriever = retriever;
        _promptBuilder = promptBuilder;
        _chatStore = chatStore;

        var o = options.Value;
        var credential = new AzureKeyCredential(o.ApiKey);
        var aoai = new AzureOpenAIClient(new Uri(o.Endpoint), credential);
        _chatClient = aoai.GetChatClient(o.ChatDeployment);
    }

    public async IAsyncEnumerable<string> StreamAnswerAsync(
        string sessionId,
        string userMessage,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var userMsg = new global::Api.Chat.ChatMessage(Guid.NewGuid().ToString("n"), sessionId, "user", userMessage, DateTimeOffset.UtcNow);
        await _chatStore.AppendMessageAsync(userMsg, cancellationToken);

        var retrieved = await _retriever.RetrieveAsync(userMessage, filter: null, cancellationToken);
        var prompt = _promptBuilder.Build(userMessage, retrieved);

        var messages = new List<OpenAI.Chat.ChatMessage>
        {
            new SystemChatMessage(prompt.System),
            new UserChatMessage(prompt.User)
        };

        AsyncCollectionResult<StreamingChatCompletionUpdate> updates =
            _chatClient.CompleteChatStreamingAsync(messages, cancellationToken: cancellationToken);

        var buffer = new System.Text.StringBuilder();
        await foreach (StreamingChatCompletionUpdate update in updates.WithCancellation(cancellationToken))
        {
            if (update.ContentUpdate.Count == 0) continue;
            string token = update.ContentUpdate[0].Text;
            buffer.Append(token);
            yield return token;
        }

        var assistantMsg = new global::Api.Chat.ChatMessage(Guid.NewGuid().ToString("n"), sessionId, "assistant", buffer.ToString(), DateTimeOffset.UtcNow);
        await _chatStore.AppendMessageAsync(assistantMsg, cancellationToken);
    }
}

