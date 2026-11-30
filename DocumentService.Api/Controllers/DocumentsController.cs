using DocumentService.Api.Auth;
using DocumentService.Logic.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.Api.Controllers;

[ApiController]
[Route("api/documents")]
[Authorize]
public sealed class DocumentsController(IDocumentManager documentManager) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument(
        [FromForm] string claimId,
        [FromForm] IFormFile file,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { code = "EMPTY_FILE", message = "No file uploaded." });

        using var memoryStream = new MemoryStream((int)Math.Min(file.Length, int.MaxValue));
        await file.CopyToAsync(memoryStream, ct);

        var saved = await documentManager.UploadDocumentAsync(
            claimId,
            file.FileName,
            file.ContentType,
            memoryStream.ToArray(),
            User.ToCurrentUser(),
            ct);

        return CreatedAtAction(nameof(GetDocument), new { id = saved.Id }, saved);
    }

    [HttpGet("claim/{claimId}")]
    public async Task<IActionResult> GetClaimDocuments(string claimId, CancellationToken ct)
    {
        var docs = await documentManager.GetClaimDocumentsAsync(claimId, ct);
        return Ok(docs);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDocument(Guid id, CancellationToken ct)
    {
        var document = await documentManager.GetDocumentAsync(id, ct);
        if (document == null)
            return NotFound();

        return File(document.FileData, document.ContentType, document.FileName);
    }
}