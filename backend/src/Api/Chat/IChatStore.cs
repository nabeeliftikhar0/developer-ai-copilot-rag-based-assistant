namespace Api.Chat;

public interface IChatStore
{
    Task<ChatSession> CreateSessionAsync(CancellationToken cancellationToken);
    Task<ChatSession?> GetSessionAsync(string sessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(string sessionId, CancellationToken cancellationToken);
    Task AppendMessageAsync(ChatMessage message, CancellationToken cancellationToken);
}

