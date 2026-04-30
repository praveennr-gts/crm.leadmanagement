using Gabriels.CRM.Application.Commands.Broker;
using Gabriels.CRM.Application.Queries.Broker;
using Gabriels.CRM.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers.Broker;

[ApiController]
[Route("api/v{version:apiVersion}/broker/agents")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerAgentsController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<BrokerAgentsController> logger) : ControllerBase
{
    // â”€â”€ Agent roster â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] int? idOffice,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetBrokerAgentsQuery(currentUser.WebsiteId, search, idOffice, isActive, page, pageSize), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idAgent:int}")]
    public async Task<IActionResult> GetById(int idAgent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerAgentByIdQuery(idAgent), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddAgentRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} adding agent {Email}", User.Identity?.Name, request.Email);
        var result = await mediator.Send(new AddBrokerAgentCommand(
            currentUser.WebsiteId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.LicenseNumber,
            request.IdOffice,
            request.CreateWebsite,
            request.SendWelcomeEmail), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idAgent:int}")]
    public async Task<IActionResult> Update(int idAgent, [FromBody] UpdateAgentRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} updating agent {IdAgent}", User.Identity?.Name, idAgent);
        await mediator.Send(new UpdateBrokerAgentCommand(
            idAgent,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.LicenseNumber,
            request.Bio,
            request.IdOffice), ct);
        return NoContent();
    }

    [HttpDelete("{idAgent:int}")]
    public async Task<IActionResult> Remove(int idAgent, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} removing agent {IdAgent}", User.Identity?.Name, idAgent);
        await mediator.Send(new RemoveBrokerAgentCommand(idAgent), ct);
        return NoContent();
    }

    [HttpGet("{idAgent:int}/stats")]
    public async Task<IActionResult> GetStats(
        int idAgent,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetAgentStatsQuery(idAgent, from, to), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idAgent:int}/listings")]
    public async Task<IActionResult> GetListings(
        int idAgent,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetAgentListingsQuery(idAgent, page, pageSize), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idAgent:int}/contacts")]
    public async Task<IActionResult> GetContacts(
        int idAgent,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetAgentContactsQuery(idAgent, page, pageSize), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idAgent:int}/territory")]
    public async Task<IActionResult> UpdateTerritory(int idAgent, [FromBody] TerritoryRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateAgentTerritoryCommand(idAgent, request.ZipCodes, request.Counties), ct);
        return NoContent();
    }

    [HttpPut("{idAgent:int}/office")]
    public async Task<IActionResult> ReassignOffice(int idAgent, [FromBody] ReassignOfficeRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} reassigning agent {IdAgent} to office {IdOffice}",
            User.Identity?.Name, idAgent, request.IdOffice);
        await mediator.Send(new ReassignAgentOfficeCommand(idAgent, request.IdOffice), ct);
        return NoContent();
    }

    [HttpPost("import")]
    public async Task<IActionResult> BulkImport([FromBody] BulkImportRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} bulk importing {Count} agents", User.Identity?.Name, request.Agents.Length);
        var agents = request.Agents.Select(a =>
            (a.FirstName, a.LastName, a.Email, a.LicenseNumber, a.OfficeName));
        var result = await mediator.Send(new BulkImportAgentsCommand(currentUser.WebsiteId, agents), ct);
        return Accepted(new { message = "Import complete.", count = result.Value });
    }

    // â”€â”€ Agent website management â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("website/payload")]
    public async Task<IActionResult> GetAgentWebsiteDefaultPayload(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentWebsiteDefaultPayloadQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idAgent:int}/website/activate")]
    public async Task<IActionResult> ActivateAgentWebsite(int idAgent, [FromBody] AgentWebsiteActivationRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} activating website for agent {IdAgent}", User.Identity?.Name, idAgent);
        await mediator.Send(new ActivateAgentWebsiteCommand(idAgent, request.IsTeam), ct);
        return Ok();
    }

    [HttpPost("{idAgent:int}/website/deactivate")]
    public async Task<IActionResult> DeactivateAgentWebsite(int idAgent, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} deactivating website for agent {IdAgent}", User.Identity?.Name, idAgent);
        await mediator.Send(new DeactivateAgentWebsiteCommand(idAgent), ct);
        return Ok();
    }

    [HttpGet("{idAgent:int}/website/plan")]
    public async Task<IActionResult> GetAgentWebsitePlan(int idAgent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentWebsitePlanQuery(idAgent), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idAgent:int}/website/homepage-templates")]
    public async Task<IActionResult> GetAgentHomePageTemplates(int idAgent, [FromQuery] int? idCategory, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentHomePageTemplatesQuery(idAgent, idCategory), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idAgent:int}/website/homepage-templates/{idTemplate:int}")]
    public async Task<IActionResult> GetAgentHomePageTemplateById(int idAgent, int idTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentHomePageTemplateByIdQuery(idAgent, idTemplate), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("{idAgent:int}/website/homepage-templates")]
    public async Task<IActionResult> SaveAgentHomePageTemplate(int idAgent, [FromBody] JsonElement homePageTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveAgentHomePageTemplateCommand(idAgent, homePageTemplate), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idAgent:int}/website/homepage-templates/{idTemplate:int}/activate")]
    public async Task<IActionResult> SetActiveAgentHomePageTemplate(int idAgent, int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new SetActiveAgentHomePageTemplateCommand(idAgent, idTemplate), ct);
        return NoContent();
    }

    [HttpDelete("{idAgent:int}/website/homepage-templates/{idTemplate:int}")]
    public async Task<IActionResult> RemoveAgentHomePageTemplate(int idAgent, int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new RemoveAgentHomePageTemplateCommand(idAgent, idTemplate), ct);
        return NoContent();
    }

    [HttpGet("{idAgent:int}/website/homepage-templates/active")]
    public async Task<IActionResult> GetActiveAgentHomePageTemplate(int idAgent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetActiveAgentHomePageTemplateQuery(idAgent), ct);
        return Ok(result.Value);
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record AddAgentRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? LicenseNumber,
    int? IdOffice,
    bool CreateWebsite = true,
    bool SendWelcomeEmail = true);

public sealed record UpdateAgentRequest(
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? LicenseNumber,
    string? Bio,
    int? IdOffice);

public sealed record TerritoryRequest(string[] ZipCodes, string[]? Counties);
public sealed record ReassignOfficeRequest(int IdOffice);
public sealed record BulkImportAgentRow(string FirstName, string LastName, string Email, string? LicenseNumber, string? OfficeName);
public sealed record BulkImportRequest(BulkImportAgentRow[] Agents);
public sealed record AgentWebsiteActivationRequest(bool IsTeam = false);

