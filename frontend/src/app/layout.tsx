import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Developer AI Copilot (RAG)",
  description: "RAG assistant for understanding and debugging code",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body style={{ margin: 0, fontFamily: "system-ui, sans-serif" }}>
        {children}
      </body>
    </html>
  );
}
