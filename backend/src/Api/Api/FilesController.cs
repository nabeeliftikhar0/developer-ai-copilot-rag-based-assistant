using Api.Rag;
using Microsoft.AspNetCore.Mvc;

namespace Api.Api;

[ApiController]
[Route("api/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IndexingService _indexing;

    public FilesController(IndexingService indexing)
    {
        _indexing = indexing;
    }

    [HttpPost]
    [RequestSizeLimit(200_000_000)]
    public async Task<IActionResult> Upload([FromForm] List<IFormFile> files, CancellationToken cancellationToken)
    {
        if (files.Count == 0)
            return BadRequest(new { error = "No files provided." });

        var result = await _indexing.IndexAsync(files, cancellationToken);
        return Ok(new
        {
            files = result.Files.Select(f => new { f.Id, fileName = f.OriginalFileName }),
            chunkCount = result.ChunkCount
        });
    }
}

