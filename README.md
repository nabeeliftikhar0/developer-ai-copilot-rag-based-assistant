# Developer AI Copilot (RAG-based Assistant)

Web-based RAG assistant for understanding/debugging code.

## Stack
- **Backend**: .NET (Web API)
- **Frontend**: Next.js
- **AI**: Azure OpenAI (embeddings + chat streaming)
- **Vector store**: In-memory (default) with a FAISS provider seam

## Setup

### 1) Configure Azure OpenAI
Edit `[backend/src/Api/appsettings.Development.json](backend/src/Api/appsettings.Development.json)` and set:
- `AzureOpenAI:Endpoint`
- `AzureOpenAI:ApiKey`
- `AzureOpenAI:ChatDeployment`
- `AzureOpenAI:EmbeddingDeployment`

### 2) Run backend

```bash
dotnet run --project backend/src/Api/Api.csproj --launch-profile http
```

Backend runs on `http://localhost:5080`.

Health check: `http://localhost:5080/api/health`
Swagger UI (dev): `http://localhost:5080/swagger`

### 3) Run frontend

```bash
cp frontend/.env.local.example frontend/.env.local
npm install --prefix frontend
npm run dev --prefix frontend
```

Frontend runs on `http://localhost:3000`.

## How it works (RAG pipeline)
1. **Upload** files to `POST /api/files` (multipart form field: `files`)
2. Backend **chunks** file text (`SimpleCodeChunker`)
3. Each chunk is **embedded** via Azure OpenAI embeddings
4. Embeddings are **indexed** in an `IVectorStore` (default: `InMemoryVectorStore`)
5. A user question is embedded, **top-k** chunks are retrieved, a prompt is constructed **with citations**
6. Azure OpenAI chat completion is called with **streaming**, and tokens are returned as **SSE** from:
   - `POST /api/chat/{sessionId}/messages:stream`

Chat history is persisted locally under `backend/src/Api/.data/`.

## Notes
- The **FAISS provider** is currently a stub (`FaissVectorStore`) behind the `IVectorStore` interface.
- To switch providers later, use `VectorStore:Provider` in `appsettings.Development.json`.
