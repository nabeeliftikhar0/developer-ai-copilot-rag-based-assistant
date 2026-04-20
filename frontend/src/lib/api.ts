export const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5080";

export type ChatMessage = {
  id: string;
  sessionId: string;
  role: "user" | "assistant";
  content: string;
  createdAt: string;
};

export type ChatSession = {
  id: string;
  createdAt: string;
};

export async function createSession(): Promise<ChatSession> {
  const res = await fetch(`${API_BASE_URL}/api/chat/sessions`, {
    method: "POST",
  });
  if (!res.ok) throw new Error(`Create session failed: ${res.status}`);
  return await res.json();
}

export async function getSession(sessionId: string): Promise<{
  session: ChatSession;
  messages: ChatMessage[];
}> {
  const res = await fetch(`${API_BASE_URL}/api/chat/sessions/${sessionId}`);
  if (!res.ok) throw new Error(`Get session failed: ${res.status}`);
  return await res.json();
}

export async function uploadFiles(files: File[]): Promise<{
  files: { id: string; fileName: string }[];
  chunkCount: number;
}> {
  const form = new FormData();
  for (const f of files) form.append("files", f);

  const res = await fetch(`${API_BASE_URL}/api/files`, {
    method: "POST",
    body: form,
  });
  if (!res.ok) throw new Error(`Upload failed: ${res.status}`);
  return await res.json();
}

export async function streamChatMessage(opts: {
  sessionId: string;
  message: string;
  onToken: (t: string) => void;
  onDone: () => void;
}): Promise<void> {
  const res = await fetch(
    `${API_BASE_URL}/api/chat/${opts.sessionId}/messages:stream`,
    {
      method: "POST",
      headers: { "content-type": "application/json" },
      body: JSON.stringify({ message: opts.message }),
    }
  );
  if (!res.ok || !res.body) throw new Error(`Stream failed: ${res.status}`);

  const reader = res.body.getReader();
  const decoder = new TextDecoder();

  let buffer = "";
  while (true) {
    const { value, done } = await reader.read();
    if (done) break;
    buffer += decoder.decode(value, { stream: true });

    // Parse SSE frames separated by blank line.
    let idx: number;
    while ((idx = buffer.indexOf("\n\n")) >= 0) {
      const frame = buffer.slice(0, idx);
      buffer = buffer.slice(idx + 2);

      const lines = frame.split("\n");
      let event = "message";
      const dataLines: string[] = [];
      for (const line of lines) {
        if (line.startsWith("event:")) event = line.slice(6).trim();
        if (line.startsWith("data:")) dataLines.push(line.slice(5));
      }
      const data = dataLines.join("\n").trimStart();

      if (event === "done") {
        opts.onDone();
        return;
      }

      // Tokens are escaped for newlines on the server.
      const token = data.replaceAll("\\n", "\n").replaceAll("\\r", "\r");
      if (token) opts.onToken(token);
    }
  }
  opts.onDone();
}

