using Gabriels.CRM.Application.Commands.Templates;
using Gabriels.CRM.Application.Queries.Templates;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/templates")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class TemplatesController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{
    // ── Email templates ────────────────────────────────────────────────────

    [HttpGet("email")]
    public async Task<IActionResult> GetEmailTemplates([FromQuery] string? tag, CancellationToken ct)
    {
        var result = await mediator.Send(new GetEmailTemplatesQuery(tag, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("email/{idTemplate:int}")]
    public async Task<IActionResult> GetEmailTemplateById(int idTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetEmailTemplateByIdQuery(idTemplate), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("email")]
    public async Task<IActionResult> AddEmailTemplate([FromBody] JsonElement template, CancellationToken ct)
    {
        var result = await mediator.Send(new AddEmailTemplateCommand(template, currentUser.WebsiteId), ct);
        return Ok(new { idTemplate = result.Value });
    }

    [HttpPut("email/{idTemplate:int}")]
    public async Task<IActionResult> UpdateEmailTemplate(int idTemplate, [FromBody] JsonElement template, CancellationToken ct)
    {
        await mediator.Send(new UpdateEmailTemplateCommand(idTemplate, template), ct);
        return NoContent();
    }

    [HttpDelete("email/{idTemplate:int}")]
    public async Task<IActionResult> DeleteEmailTemplate(int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new DeleteEmailTemplateCommand(idTemplate), ct);
        return NoContent();
    }

    [HttpGet("email/groups")]
    public async Task<IActionResult> GetEmailTemplateGroups(CancellationToken ct)
    {
        var result = await mediator.Send(new GetEmailTemplateGroupsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("email/{idTemplate:int}/group")]
    public async Task<IActionResult> MoveEmailTemplateGroup(int idTemplate, [FromBody] MoveTemplateGroupRequest request, CancellationToken ct)
    {
        await mediator.Send(new MoveEmailTemplateGroupCommand(idTemplate, request.IdGroup), ct);
        return NoContent();
    }

    [HttpGet("email/listing-section")]
    public async Task<IActionResult> GetEmailTemplateListingSection(CancellationToken ct)
    {
        var result = await mediator.Send(new GetEmailTemplateListingSectionQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("email/invalid-subject-terms")]
    public async Task<IActionResult> GetEmailSubjectInvalidTerms(CancellationToken ct)
    {
        var result = await mediator.Send(new GetEmailSubjectInvalidTermsQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("email/footer-html")]
    public async Task<IActionResult> GetFooterHtml(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplateFooterHtmlQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Favorites ──────────────────────────────────────────────────────────

    [HttpGet("email/favorites")]
    public async Task<IActionResult> GetFavoriteTemplates(CancellationToken ct)
    {
        var result = await mediator.Send(new GetFavoriteTemplatesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("email/{idTemplate:int}/favorite")]
    public async Task<IActionResult> SetFavoriteEmailTemplate(int idTemplate, [FromBody] SetFavoriteRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetFavoriteEmailTemplateCommand(idTemplate, request.IsFavorite, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // ── Website templates ──────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetTemplates([FromQuery] string? type, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplatesQuery(type, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idTemplate:int}")]
    public async Task<IActionResult> GetTemplateById(int idTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplateByIdQuery(idTemplate), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> AddTemplate([FromBody] JsonElement template, CancellationToken ct)
    {
        var result = await mediator.Send(new AddTemplateCommand(template, currentUser.WebsiteId), ct);
        return Ok(new { idTemplate = result.Value });
    }

    [HttpPut("{idTemplate:int}")]
    public async Task<IActionResult> UpdateTemplate(int idTemplate, [FromBody] JsonElement template, CancellationToken ct)
    {
        await mediator.Send(new UpdateTemplateCommand(idTemplate, template), ct);
        return NoContent();
    }

    [HttpDelete("{idTemplate:int}")]
    public async Task<IActionResult> DeleteTemplate(int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new DeleteTemplateCommand(idTemplate), ct);
        return NoContent();
    }

    [HttpGet("tags")]
    public async Task<IActionResult> GetTemplatesTags(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplatesTagsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("themes")]
    public async Task<IActionResult> GetThemes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetThemesQuery(), ct);
        return Ok(result.Value);
    }

    // ── Drafts ─────────────────────────────────────────────────────────────

    [HttpGet("drafts")]
    public async Task<IActionResult> GetDrafts(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplateDraftsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("drafts")]
    public async Task<IActionResult> SaveDraft([FromBody] JsonElement draft, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveTemplateDraftCommand(draft, currentUser.WebsiteId), ct);
        return Ok(new { idDraft = result.Value });
    }

    [HttpDelete("drafts")]
    public async Task<IActionResult> DeleteDrafts([FromBody] DeleteDraftsRequest request, CancellationToken ct)
    {
        await mediator.Send(new DeleteTemplateDraftsCommand(request.IdDrafts), ct);
        return NoContent();
    }

    // ── Sharing ────────────────────────────────────────────────────────────

    [HttpGet("{idTemplate:int}/share-option")]
    public async Task<IActionResult> GetShareOption(int idTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTemplateShareOptionQuery(idTemplate), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idTemplate:int}/share-option")]
    public async Task<IActionResult> SetShareOption(int idTemplate, [FromBody] ShareOptionRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetTemplateShareOptionCommand(idTemplate, request.ShareOption, request.IdTargets), ct);
        return NoContent();
    }

    // ── Cross-marketing ────────────────────────────────────────────────────

    [HttpGet("cross-marketing-website")]
    public async Task<IActionResult> GetCrossMarketingWebsiteTemplates(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCrossMarketingWebsiteTemplatesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("cross-marketing-website/enable")]
    public async Task<IActionResult> EnableCrossMarketingTemplates([FromBody] EnableCrossMarketingRequest request, CancellationToken ct)
    {
        await mediator.Send(new EnableCrossMarketingTemplatesCommand(request.IdTemplates, request.Enabled, currentUser.WebsiteId), ct);
        return NoContent();
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record MoveTemplateGroupRequest(int IdGroup);
public sealed record SetFavoriteRequest(bool IsFavorite);
public sealed record DeleteDraftsRequest(int[] IdDrafts);
public sealed record ShareOptionRequest(int ShareOption, int[]? IdTargets);
public sealed record EnableCrossMarketingRequest(int[] IdTemplates, bool Enabled);
