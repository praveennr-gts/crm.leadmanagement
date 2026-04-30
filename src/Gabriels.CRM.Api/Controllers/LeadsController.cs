using Gabriels.CRM.Application.Commands.Leads;
using Gabriels.CRM.Application.Queries.Leads;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/leads")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class LeadsController(IMediator mediator) : ControllerBase
{

    // ── Core CRUD ──────────────────────────────────────────────────────────

    [HttpGet("{idLead:int}")]
    public async Task<IActionResult> GetById(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchLeadsQuery query, CancellationToken ct)
    {
        var result = await mediator.Send(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLeadCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { idLead = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{idLead:int}")]
    public async Task<IActionResult> Update(int idLead, [FromBody] UpdateLeadCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command with { IdLead = idLead }, ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idLead:int}")]
    public async Task<IActionResult> Delete(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteLeadCommand(idLead), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    // ── Assignment / status ────────────────────────────────────────────────

    [HttpPut("{idLead:int}/reassign")]
    public async Task<IActionResult> ReassignLead(int idLead, [FromBody] ReassignLeadRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ReassignLeadCommand(idLead, request.IdAgent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("{idLead:int}/status")]
    public async Task<IActionResult> UpdateStatus(int idLead, [FromBody] UpdateLeadStatusRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateLeadStatusCommand(idLead, request.IdContactStatus, request.Note), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpGet("{idLead:int}/contact-status-type")]
    public async Task<IActionResult> GetContactStatusTypeAndFlag(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadStatusTypeFlagQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    // ── Customer info ──────────────────────────────────────────────────────

    [HttpGet("{idLead:int}/customer-info")]
    public async Task<IActionResult> GetCustomerInfo(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadCustomerInfoQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPut("{idLead:int}/customer-info")]
    public async Task<IActionResult> UpdateCustomerInfo(int idLead, [FromBody] UpdateCustomerInfoRequest request, CancellationToken ct)
    {
        var customer = new Customer
        {
            IdLead = idLead,
            IdAgentSales = request.IdAgentSales,
            IdAgentSim = request.IdAgentSim,
            IdAgentCsm = request.IdAgentCsm,
            IdContractTerm = request.IdContractTerm,
            ImplementationCycle = request.ImplementationCycle,
            BetaSiteUrl = request.BetaSiteUrl,
            ProductionLaunchUrl = request.ProductionLaunchUrl,
            IdAccountGroup = request.IdAccountGroup,
            AdminSiteUrl = request.AdminSiteUrl,
            SiteName = request.SiteName,
            BetaSiteStatus = request.BetaSiteStatus,
            ImplementationType = request.ImplementationType,
            CustomerTier = request.CustomerTier,
            EstimatedLaunchDate = request.EstimatedLaunchDate
        };
        var result = await mediator.Send(new UpdateLeadCustomerInfoCommand(customer), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Lead update requests ───────────────────────────────────────────────

    [HttpPost("{idLead:int}/update-request")]
    public async Task<IActionResult> RequestLeadUpdate(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestLeadUpdateCommand(idLead), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{idLead:int}/update-request/reply")]
    public async Task<IActionResult> ReplyToLeadUpdateRequest(int idLead, [FromBody] LeadUpdateReplyRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ReplyToLeadUpdateRequestCommand(idLead, request.Reply), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{idLead:int}/forward")]
    public async Task<IActionResult> ForwardLead(int idLead, [FromBody] ForwardLeadRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ForwardLeadCommand(idLead, request.IdAgent, request.Message), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Referrals ──────────────────────────────────────────────────────────

    [HttpGet("{idLead:int}/referrals")]
    public async Task<IActionResult> GetReferrals(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadReferralsQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("referrals/all")]
    public async Task<IActionResult> GetAllReferrals([FromQuery] LeadReferralFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllLeadReferralsQuery(filter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("referrals/sources")]
    public async Task<IActionResult> GetReferralSources(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadReferralSourcesQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idLead:int}/referrals")]
    public async Task<IActionResult> AddReferral(int idLead, [FromBody] AddLeadReferralRequest request, CancellationToken ct)
    {
        var referral = new LeadReferral
        {
            IdLead = idLead,
            ReferralSource = request.ReferralSource ?? string.Empty,
            ReferringAgent = request.ReferringAgent ?? string.Empty,
            ClientName = request.ClientName ?? string.Empty,
            ClientPhoneNo = request.ClientPhoneNo ?? string.Empty,
            Service = request.Service ?? string.Empty,
            Category = request.Category ?? string.Empty,
            AgentFee = request.AgentFee,
            Notes = request.Notes ?? string.Empty,
            Status = request.Status ?? string.Empty,
            ReferralType = request.ReferralType ?? string.Empty,
            IdAgent = request.IdAgent ?? string.Empty
        };
        var result = await mediator.Send(new AddLeadReferralCommand(referral), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpDelete("{idLead:int}/referrals/{idReferral:int}")]
    public async Task<IActionResult> DeleteReferral(int idLead, int idReferral, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteLeadReferralCommand(idLead, idReferral), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    // ── Record associations ────────────────────────────────────────────────

    [HttpDelete("{idLead:int}/record-associations/{idRecord:int}")]
    public async Task<IActionResult> DeleteRecordAssociation(int idLead, int idRecord, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteLeadRecordAssociationCommand(idLead, idRecord), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpPost("{idLead:int}/listing-associations")]
    public async Task<IActionResult> AddListingAssociation(int idLead, [FromBody] AddLeadListingAssociationRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddLeadListingAssociationCommand(idLead, request.IdListing), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Child contacts ─────────────────────────────────────────────────────

    [HttpGet("{idLead:int}/child-contacts")]
    public async Task<IActionResult> GetChildContacts(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadChildContactsQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Agent ranking ──────────────────────────────────────────────────────

    [HttpGet("{idLead:int}/agents-ranked")]
    public async Task<IActionResult> GetAgentsRanked(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsRankedQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Lead routing ───────────────────────────────────────────────────────

    [HttpPost("{idLead:int}/routing/start")]
    public async Task<IActionResult> StartLeadRouting(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new StartLeadRoutingCommand(idLead), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpGet("{idLead:int}/routing")]
    public async Task<IActionResult> GetLeadRouting(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadRoutingQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPut("{idLead:int}/routing")]
    public async Task<IActionResult> UpdateLeadRouting(int idLead, [FromBody] UpdateLeadRoutingRequest request, CancellationToken ct)
    {
        var routing = new LeadRouting
        {
            RoutingAgentList = request.RoutingAgentList,
            Active = request.Active,
            RoutingMode = request.RoutingMode
        };
        var result = await mediator.Send(new UpdateLeadRoutingCommand(idLead, routing), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpGet("routing/agents-on-duty")]
    public async Task<IActionResult> GetAgentsOnDuty(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsOnDutyQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Floor duty ─────────────────────────────────────────────────────────

    [HttpPost("routing/floor-duty/request")]
    public async Task<IActionResult> RequestFloorDuty([FromBody] FloorDutyRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestFloorDutyCommand(request.IdAgent, request.StartTime, request.EndTime), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpGet("routing/floor-duty/schedule")]
    public async Task<IActionResult> GetFloorDutySchedule(CancellationToken ct)
    {
        var result = await mediator.Send(new GetFloorDutyScheduleQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Wizard context ─────────────────────────────────────────────────────

    [HttpGet("{idLead:int}/wizard-context")]
    public async Task<IActionResult> GetWizardContext(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadWizardContextQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record ReassignLeadRequest(int IdAgent);
public sealed record UpdateLeadStatusRequest(int IdContactStatus, string? Note);
public sealed record ForwardLeadRequest(int IdAgent, string? Message);
public sealed record LeadUpdateReplyRequest(string Reply);

public sealed record UpdateCustomerInfoRequest(
    string? IdAgentSales, string? IdAgentSim, string? IdAgentCsm,
    int IdContractTerm, int ImplementationCycle,
    string? BetaSiteUrl, string? ProductionLaunchUrl,
    int IdAccountGroup, string? AdminSiteUrl, string? SiteName,
    int BetaSiteStatus, int ImplementationType, int CustomerTier,
    string? EstimatedLaunchDate);

public sealed record AddLeadReferralRequest(
    string? ReferralSource, string? ReferringAgent, string? ClientName,
    string? ClientPhoneNo, string? Service, string? Category,
    decimal AgentFee, string? Notes, string? Status,
    string? ReferralType, string? IdAgent);

public sealed record AddLeadListingAssociationRequest(int IdListing);
public sealed record UpdateLeadRoutingRequest(List<string> RoutingAgentList, bool Active, int RoutingMode);
public sealed record FloorDutyRequest(int IdAgent, DateTimeOffset StartTime, DateTimeOffset EndTime);
