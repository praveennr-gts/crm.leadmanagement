using Gabriels.CRM.Application.Commands.Files;
using Gabriels.CRM.Application.Queries.Files;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces FilesHandler.ashx (10 actions) — file library CRUD, protected files,
/// file tags, and sharing options.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/files")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class FilesController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── File library ───────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetFiles([FromQuery] string? tag, CancellationToken ct)
    {
        var result = await mediator.Send(new GetFilesQuery(currentUser.UserId, tag), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("tags")]
    public async Task<IActionResult> GetFileTags(CancellationToken ct)
    {
        var result = await mediator.Send(new GetFileTagsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> CreateFile([FromBody] FileRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateFileCommand(
            request.FileName, request.Description, request.Tags, request.Url, currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("{idFile:int}")]
    public async Task<IActionResult> UpdateFile(int idFile, [FromBody] FileRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateFileCommand(
            idFile, request.FileName, request.Description, request.Tags, request.Url, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idFile:int}")]
    public async Task<IActionResult> DeleteFile(int idFile, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteFileCommand(idFile, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Protected files ────────────────────────────────────────────────────

    [HttpGet("protected")]
    public async Task<IActionResult> GetProtectedFiles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetProtectedFilesQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("protected/{idFile:int}")]
    public async Task<IActionResult> UpdateProtectedFile(int idFile, [FromBody] ProtectedFileRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateProtectedFileCommand(
            idFile, request.Description, request.IsVisible, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("protected/{idFile:int}")]
    public async Task<IActionResult> DeleteProtectedFile(int idFile, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteProtectedFileCommand(idFile, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Sharing ────────────────────────────────────────────────────────────

    [HttpGet("{idFile:int}/share-option")]
    public async Task<IActionResult> GetShareOption(int idFile, CancellationToken ct)
    {
        var result = await mediator.Send(new GetFileShareOptionQuery(idFile), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{idFile:int}/share-option")]
    public async Task<IActionResult> SetShareOption(int idFile, [FromBody] FileShareOptionRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new SetFileShareOptionCommand(
            idFile, request.ShareOption, request.IdTargets), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record FileRequest(string FileName, string? Description, string[]? Tags, string? Url);
public sealed record ProtectedFileRequest(string? Description, bool IsVisible);
public sealed record FileShareOptionRequest(int ShareOption, int[]? IdTargets);
