using System.Text;
using Api.Rag;
using Microsoft.AspNetCore.Mvc;

namespace Api.Api;

[ApiController]
public sealed class ChatStreamController : ControllerBase
{
    private readonly RagChatService _chat;

    public ChatStreamController(RagChatService chat)
    {
        _chat = chat;
    }

    public sealed record StreamRequest(string Message);

    [HttpPost("api/chat/{sessionId}/messages:stream")]
    public async Task Stream(string sessionId, [FromBody] StreamRequest request, CancellationToken cancellationToken)
    {
        Response.StatusCode = 200;
        Response.Headers.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        await Response.Body.FlushAsync(cancellationToken);

        await foreach (string token in _chat.StreamAnswerAsync(sessionId, request.Message, cancellationToken))
        {
            // SSE event: data: <token>\n\n
            string payload = $"data: {EscapeForSse(token)}\n\n";
            byte[] bytes = Encoding.UTF8.GetBytes(payload);
            await Response.Body.WriteAsync(bytes, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }

        // Signal completion.
        await Response.Body.WriteAsync(Encoding.UTF8.GetBytes("event: done\ndata: ok\n\n"), cancellationToken);
        await Response.Body.FlushAsync(cancellationToken);
    }

    private static string EscapeForSse(string s)
    {
        // Keep SSE framing intact; client concatenates tokens.
        return s.Replace("\r", "\\r").Replace("\n", "\\n");
    }
}

