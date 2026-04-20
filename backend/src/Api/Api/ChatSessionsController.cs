using Api.Chat;
using Microsoft.AspNetCore.Mvc;

namespace Api.Api;

[ApiController]
[Route("api/chat/sessions")]
public sealed class ChatSessionsController : ControllerBase
{
    private readonly IChatStore _store;

    public ChatSessionsController(IChatStore store)
    {
        _store = store;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var session = await _store.CreateSessionAsync(cancellationToken);
        return Ok(session);
    }

    [HttpGet("{sessionId}")]
    public async Task<IActionResult> Get(string sessionId, CancellationToken cancellationToken)
    {
        var session = await _store.GetSessionAsync(sessionId, cancellationToken);
        if (session is null) return NotFound();

        var messages = await _store.GetMessagesAsync(sessionId, cancellationToken);
        return Ok(new { session, messages });
    }
}

