using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces ElasticSearchContactSyncController from the legacy ApplicationService.
/// Triggers manual ES re-indexing for contacts. Admin/SyncManager role required.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Roles = "Admin,SyncManager")]
public sealed class SyncController(
    IMediator mediator,
    IContactRepository contactRepository,
    ILogger<SyncController> logger) : ControllerBase
{
    [HttpPost("contacts/{idContact:int}")]
    public async Task<IActionResult> SyncContact(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new IndexContactCommand(idContact), ct);
        return result.IsSuccess
            ? Ok(new { indexed = idContact })
            : BadRequest(result.Error);
    }

    [HttpPost("contacts/batch")]
    public async Task<IActionResult> SyncContactBatch([FromBody] IReadOnlyList<int> idContacts, CancellationToken ct)
    {
        if (idContacts.Count > 500)
            return BadRequest("Batch size cannot exceed 500.");

        var results = new List<object>();
        foreach (var id in idContacts)
        {
            var result = await mediator.Send(new IndexContactCommand(id), ct);
            results.Add(new { idContact = id, success = result.IsSuccess, error = result.Error });
        }

        logger.LogInformation("Batch sync: {Total} contacts, {Failed} failures",
            idContacts.Count,
            results.Count(r => !(bool)r.GetType().GetProperty("success")!.GetValue(r)!));

        return Ok(results);
    }

    [HttpPost("contacts/all")]
    public async Task<IActionResult> SyncAllContacts([FromQuery] int idContext, CancellationToken ct)
    {
        if (idContext <= 0) return BadRequest("A valid context id is required.");

        logger.LogInformation("Starting full contact sync for context {IdContext}", idContext);

        var logs = await contactRepository.GetUnprocessedChangeLogsAsync(ct);
        var indexed = 0;
        var failed = 0;

        foreach (var log in logs)
        {
            var result = await mediator.Send(new IndexContactCommand(log.IdContact), ct);
            if (result.IsSuccess) indexed++;
            else failed++;
        }

        return Ok(new { indexed, failed, total = logs.Count });
    }
}
