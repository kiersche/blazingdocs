using System;
using System.IO;
using System.Threading.Tasks;
using blazingdocs.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController(DocumentInbox inbox) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List() => Ok(await inbox.List());

    [HttpGet("types")]
    public async Task<IActionResult> Types() => Ok(await inbox.Types());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) =>
        await inbox.Read(id) is { } edit ? Ok(edit) : NotFound();

    [HttpPost]
    [RequestSizeLimit(105_000_000)]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (Request.Headers["Sec-Fetch-Site"] == "cross-site")
            return StatusCode(StatusCodes.Status403Forbidden);
        var name = Path.GetFileName(file.FileName.Replace('\\', '/'));
        await using var input = file.OpenReadStream();
        var header = new byte[5];
        if (string.IsNullOrWhiteSpace(name) || name.Contains('\0') || file.Length < header.Length)
            return BadRequest("Ungültige PDF-Datei.");
        await input.ReadExactlyAsync(header);
        if (!header.AsSpan().SequenceEqual("%PDF-"u8))
            return BadRequest("Die Datei hat keinen PDF-Kopf.");
        input.Position = 0;
        var id = await inbox.Import(input, name);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> Pdf(int id)
    {
        try
        {
            var stream = await inbox.Open(id);
            if (stream == null) return NotFound();
            Response.Headers.ContentDisposition = "attachment";
            Response.Headers.CacheControl = "private, no-store";
            return File(stream, "application/pdf", enableRangeProcessing: true);
        }
        catch (IOException)
        {
            return Problem("Dokumentdatei nicht verfügbar.", statusCode: 503);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Save(int id, DocumentEdit edit)
    {
        try
        {
            return await inbox.Save(id, edit) is { } result ? Ok(result) : NotFound();
        }
        catch (ArgumentException error)
        {
            return BadRequest(error.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Das Dokument wurde inzwischen geändert. Bitte neu öffnen.");
        }
    }
}
