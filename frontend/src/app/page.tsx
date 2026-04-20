"use client";

import { FileUpload } from "@/components/FileUpload";
import { Chat } from "@/components/Chat";

export default function Home() {
  return (
    <main style={page}>
      <div style={header}>
        <div style={{ fontSize: 18, fontWeight: 700 }}>
          Developer AI Copilot (RAG)
        </div>
        <div style={{ color: "#6b7280", fontSize: 13 }}>
          Upload code → embed → retrieve → streamed answers with citations
        </div>
      </div>

      <div style={grid}>
        <div style={{ display: "flex", flexDirection: "column", gap: 12 }}>
          <FileUpload onIndexed={() => {}} />
          <div style={note}>
            Set <code>NEXT_PUBLIC_API_BASE_URL</code> to your backend URL.
          </div>
        </div>
        <Chat />
      </div>
    </main>
  );
}

const page: React.CSSProperties = {
  minHeight: "100vh",
  padding: 24,
  background: "#f8fafc",
};

const header: React.CSSProperties = {
  marginBottom: 16,
};

const grid: React.CSSProperties = {
  display: "grid",
  gridTemplateColumns: "380px 1fr",
  gap: 16,
  alignItems: "start",
};

const note: React.CSSProperties = {
  border: "1px dashed #cbd5e1",
  borderRadius: 12,
  padding: 12,
  color: "#334155",
  background: "white",
  fontSize: 13,
};
