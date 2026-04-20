var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOptions<Api.Rag.AzureOpenAIOptions>()
    .Bind(builder.Configuration.GetSection("AzureOpenAI"))
    .ValidateOnStart();

builder.Services.AddOptions<Api.Rag.RagOptions>()
    .Bind(builder.Configuration.GetSection("Rag"))
    .ValidateOnStart();

builder.Services.AddOptions<Api.VectorStore.VectorStoreOptions>()
    .Bind(builder.Configuration.GetSection("VectorStore"))
    .ValidateOnStart();

builder.Services.AddSingleton<Api.Storage.IFileStorage, Api.Storage.LocalFileStorage>();
builder.Services.AddSingleton<Api.Rag.ICodeChunker, Api.Rag.SimpleCodeChunker>();
builder.Services.AddSingleton<Api.Rag.IEmbeddingService, Api.Rag.AzureOpenAIEmbeddingService>();
builder.Services.AddSingleton<Api.VectorStore.InMemoryVectorStore>();
builder.Services.AddSingleton<Api.VectorStore.FaissVectorStore>();
builder.Services.AddSingleton<Api.VectorStore.IVectorStore>(sp =>
{
    var o = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<Api.VectorStore.VectorStoreOptions>>().Value;
    return string.Equals(o.Provider, "Faiss", StringComparison.OrdinalIgnoreCase)
        ? sp.GetRequiredService<Api.VectorStore.FaissVectorStore>()
        : sp.GetRequiredService<Api.VectorStore.InMemoryVectorStore>();
});
builder.Services.AddSingleton<Api.Rag.IRetriever, Api.Rag.DefaultRetriever>();
builder.Services.AddSingleton<Api.Rag.IPromptBuilder, Api.Rag.DefaultPromptBuilder>();
builder.Services.AddSingleton<Api.Rag.IndexingService>();
builder.Services.AddSingleton<Api.Chat.IChatStore, Api.Chat.LocalChatStore>();
builder.Services.AddSingleton<Api.Rag.RagChatService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(policy =>
{
    policy
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowed(_ => true);
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
