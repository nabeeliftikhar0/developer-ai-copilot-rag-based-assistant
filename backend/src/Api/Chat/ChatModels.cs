namespace Api.Chat;

public sealed record ChatSession(string Id, DateTimeOffset CreatedAt);

public sealed record ChatMessage(
    string Id,
    string SessionId,
    string Role, // "user" | "assistant"
    string Content,
    DateTimeOffset CreatedAt
);

