"use client";

import { useEffect, useMemo, useState } from "react";
import {
  ChatMessage,
  createSession,
  getSession,
  streamChatMessage,
} from "@/lib/api";

export function Chat() {
  const [sessionId, setSessionId] = useState<string | null>(null);
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [input, setInput] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    (async () => {
      const s = await createSession();
      setSessionId(s.id);
      const snapshot = await getSession(s.id);
      setMessages(snapshot.messages);
    })().catch(() => {
      // handled in UI via messages area
    });
  }, []);

  const canSend = useMemo(
    () => !busy && !!sessionId && input.trim().length > 0,
    [busy, sessionId, input]
  );

  async function send() {
    if (!sessionId) return;
    const userText = input.trim();
    if (!userText) return;
    setInput("");
    setBusy(true);

    const now = new Date().toISOString();
    const userMsg: ChatMessage = {
      id: crypto.randomUUID(),
      sessionId,
      role: "user",
      content: userText,
      createdAt: now,
    };
    const assistantMsg: ChatMessage = {
      id: crypto.randomUUID(),
      sessionId,
      role: "assistant",
      content: "",
      createdAt: now,
    };

    setMessages((m) => [...m, userMsg, assistantMsg]);

    try {
      await streamChatMessage({
        sessionId,
        message: userText,
        onToken: (t) => {
          setMessages((m) => {
            const copy = [...m];
            const lastIdx = copy.findLastIndex((x) => x.role === "assistant");
            if (lastIdx >= 0) {
              copy[lastIdx] = { ...copy[lastIdx], content: copy[lastIdx].content + t };
            }
            return copy;
          });
        },
        onDone: () => {},
      });
    } finally {
      setBusy(false);
    }
  }

  return (
    <div style={card}>
      <div style={{ fontWeight: 600, marginBottom: 8 }}>Chat</div>
      <div style={log}>
        {messages.length === 0 ? (
          <div style={{ color: "#6b7280", fontSize: 13 }}>
            Create a session, upload files, then ask questions like “Where is X defined?” or
            “Explain this error and likely fixes.”
          </div>
        ) : (
          messages.map((m) => (
            <div key={m.id} style={{ marginBottom: 10 }}>
              <div style={{ fontSize: 12, color: "#6b7280" }}>
                {m.role === "user" ? "You" : "Assistant"}
              </div>
              <pre style={bubble(m.role)}>{m.content}</pre>
            </div>
          ))
        )}
      </div>
      <div style={{ display: "flex", gap: 8, marginTop: 10 }}>
        <input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="Ask about the uploaded code…"
          style={inputStyle}
          disabled={busy || !sessionId}
          onKeyDown={(e) => {
            if (e.key === "Enter" && (e.metaKey || e.ctrlKey)) send();
          }}
        />
        <button onClick={send} disabled={!canSend} style={buttonStyle(!canSend)}>
          {busy ? "Streaming…" : "Send"}
        </button>
      </div>
      <div style={{ marginTop: 6, fontSize: 12, color: "#6b7280" }}>
        Tip: press Ctrl/⌘ + Enter to send.
      </div>
    </div>
  );
}

const card: React.CSSProperties = {
  border: "1px solid #e5e7eb",
  borderRadius: 12,
  padding: 12,
  background: "white",
  display: "flex",
  flexDirection: "column",
  minHeight: 420,
};

const log: React.CSSProperties = {
  flex: 1,
  border: "1px solid #f3f4f6",
  borderRadius: 10,
  padding: 10,
  overflow: "auto",
  background: "#fafafa",
};

const inputStyle: React.CSSProperties = {
  flex: 1,
  border: "1px solid #e5e7eb",
  borderRadius: 10,
  padding: "10px 12px",
  outline: "none",
};

const buttonStyle = (disabled: boolean): React.CSSProperties => ({
  border: "1px solid #111827",
  background: disabled ? "#9ca3af" : "#111827",
  color: "white",
  borderRadius: 10,
  padding: "10px 14px",
  cursor: disabled ? "not-allowed" : "pointer",
});

const bubble = (role: "user" | "assistant"): React.CSSProperties => ({
  margin: 0,
  whiteSpace: "pre-wrap",
  fontFamily:
    'ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", "Courier New", monospace',
  fontSize: 13,
  lineHeight: 1.5,
  padding: 10,
  borderRadius: 10,
  background: role === "user" ? "#fff" : "#eef2ff",
  border: "1px solid #e5e7eb",
});

