using System.Text.Json;
using Api.Rag;
using Microsoft.Extensions.Options;

namespace Api.Chat;

public sealed class LocalChatStore : IChatStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly object _gate = new();
    private readonly string _sessionsPath;
    private readonly string _messagesDir;

    public LocalChatStore(IOptions<RagOptions> ragOptions)
    {
        string dataDir = ragOptions.Value.DataDir;
        string root = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", dataDir);
        Directory.CreateDirectory(root);

        _sessionsPath = Path.Combine(root, "sessions.json");
        _messagesDir = Path.Combine(root, "messages");
        Directory.CreateDirectory(_messagesDir);
    }

    public Task<ChatSession> CreateSessionAsync(CancellationToken cancellationToken)
    {
        var session = new ChatSession(Guid.NewGuid().ToString("n"), DateTimeOffset.UtcNow);
        lock (_gate)
        {
            var sessions = ReadSessionsUnsafe();
            sessions.Add(session);
            File.WriteAllText(_sessionsPath, JsonSerializer.Serialize(sessions, JsonOptions));
        }
        return Task.FromResult(session);
    }

    public Task<ChatSession?> GetSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            var sessions = ReadSessionsUnsafe();
            return Task.FromResult<ChatSession?>(sessions.FirstOrDefault(s => s.Id == sessionId));
        }
    }

    public Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(string sessionId, CancellationToken cancellationToken)
    {
        string path = MessagesPath(sessionId);
        if (!System.IO.File.Exists(path))
            return Task.FromResult<IReadOnlyList<ChatMessage>>([]);

        var messages = new List<ChatMessage>();
        foreach (string line in System.IO.File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var msg = JsonSerializer.Deserialize<ChatMessage>(line, JsonOptions);
            if (msg is not null) messages.Add(msg);
        }
        return Task.FromResult<IReadOnlyList<ChatMessage>>(messages);
    }

    public Task AppendMessageAsync(ChatMessage message, CancellationToken cancellationToken)
    {
        string path = MessagesPath(message.SessionId);
        string line = JsonSerializer.Serialize(message, JsonOptions);
        lock (_gate)
        {
            System.IO.File.AppendAllText(path, line + "\n");
        }
        return Task.CompletedTask;
    }

    private List<ChatSession> ReadSessionsUnsafe()
    {
        if (!System.IO.File.Exists(_sessionsPath))
            return [];

        string json = System.IO.File.ReadAllText(_sessionsPath);
        return JsonSerializer.Deserialize<List<ChatSession>>(json, JsonOptions) ?? [];
    }

    private string MessagesPath(string sessionId) => Path.Combine(_messagesDir, $"{sessionId}.jsonl");
}

