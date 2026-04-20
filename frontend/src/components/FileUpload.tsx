"use client";

import { useState } from "react";
import { uploadFiles } from "@/lib/api";

export function FileUpload(props: {
  onIndexed: (info: { chunkCount: number; fileNames: string[] }) => void;
}) {
  const [busy, setBusy] = useState(false);
  const [last, setLast] = useState<string>("");

  return (
    <div style={card}>
      <div style={{ fontWeight: 600, marginBottom: 8 }}>Upload code files</div>
      <input
        type="file"
        multiple
        onChange={async (e) => {
          const files = Array.from(e.target.files ?? []);
          if (files.length === 0) return;
          setBusy(true);
          setLast("");
          try {
            const res = await uploadFiles(files);
            setLast(`Indexed ${res.chunkCount} chunks from ${res.files.length} files`);
            props.onIndexed({
              chunkCount: res.chunkCount,
              fileNames: res.files.map((f) => f.fileName),
            });
          } catch (err) {
            setLast(err instanceof Error ? err.message : "Upload failed");
          } finally {
            setBusy(false);
            e.currentTarget.value = "";
          }
        }}
        disabled={busy}
      />
      <div style={{ marginTop: 8, color: "#555", fontSize: 13 }}>
        {busy ? "Indexing..." : last}
      </div>
    </div>
  );
}

const card: React.CSSProperties = {
  border: "1px solid #e5e7eb",
  borderRadius: 12,
  padding: 12,
  background: "white",
};

