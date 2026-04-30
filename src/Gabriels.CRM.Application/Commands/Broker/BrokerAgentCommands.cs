using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// â”€â”€ Add agent â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record AddBrokerAgentCommand(
    int IdWebsite,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? LicenseNumber,
    int? IdOffice,
    bool CreateWebsite,
    bool SendWelcomeEmail)
    : IRequest<Result<int>>;

public sealed class AddBrokerAgentCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<AddBrokerAgentCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddBrokerAgentCommand cmd, CancellationToken ct)
    {
        var agent = new Agent
        {
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            AgentNameFirst = cmd.FirstName,
            AgentNameLast = cmd.LastName,
            Phone = cmd.Phone,
            AgentPhonePrimary = cmd.Phone,
            LicenseNumber = cmd.LicenseNumber,
            IdOffice = cmd.IdOffice,
            IdWebsite = cmd.IdWebsite
        };
        var id = await repository.AddAgentAsync(agent, cmd.Email, cmd.CreateWebsite, cmd.SendWelcomeEmail, ct);
        return Result.Success(id);
    }
}

// â”€â”€ Update agent â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record UpdateBrokerAgentCommand(
    int IdAgent,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? LicenseNumber,
    string? Bio,
    int? IdOffice)
    : IRequest<Result>;

public sealed class UpdateBrokerAgentCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<UpdateBrokerAgentCommand, Result>
{
    public async Task<Result> Handle(UpdateBrokerAgentCommand cmd, CancellationToken ct)
    {
        var agent = new Agent
        {
            IdBrokerAgent = cmd.IdAgent,
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            AgentNameFirst = cmd.FirstName,
            AgentNameLast = cmd.LastName,
            Email = cmd.Email,
            AgentEmail = cmd.Email,
            Phone = cmd.Phone,
            AgentPhonePrimary = cmd.Phone,
            LicenseNumber = cmd.LicenseNumber,
            Bio = cmd.Bio,
            AgentProfile = cmd.Bio,
            IdOffice = cmd.IdOffice
        };
        await repository.UpdateAgentAsync(agent, ct);
        return Result.Success();
    }
}

// â”€â”€ Remove agent â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record RemoveBrokerAgentCommand(int IdAgent) : IRequest<Result>;

public sealed class RemoveBrokerAgentCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<RemoveBrokerAgentCommand, Result>
{
    public async Task<Result> Handle(RemoveBrokerAgentCommand cmd, CancellationToken ct)
    {
        await repository.RemoveAgentAsync(cmd.IdAgent, ct);
        return Result.Success();
    }
}

// â”€â”€ Update territory â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record UpdateAgentTerritoryCommand(
    int IdAgent,
    string[] ZipCodes,
    string[]? Counties)
    : IRequest<Result>;

public sealed class UpdateAgentTerritoryCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<UpdateAgentTerritoryCommand, Result>
{
    public async Task<Result> Handle(UpdateAgentTerritoryCommand cmd, CancellationToken ct)
    {
        await repository.UpdateAgentTerritoryAsync(cmd.IdAgent, cmd.ZipCodes, cmd.Counties, ct);
        return Result.Success();
    }
}

// â”€â”€ Reassign office â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ReassignAgentOfficeCommand(int IdAgent, int IdOffice) : IRequest<Result>;

public sealed class ReassignAgentOfficeCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<ReassignAgentOfficeCommand, Result>
{
    public async Task<Result> Handle(ReassignAgentOfficeCommand cmd, CancellationToken ct)
    {
        await repository.ReassignAgentOfficeAsync(cmd.IdAgent, cmd.IdOffice, ct);
        return Result.Success();
    }
}

// â”€â”€ Bulk import â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record BulkImportAgentsCommand(
    int IdWebsite,
    IEnumerable<(string FirstName, string LastName, string Email, string? LicenseNumber, string? OfficeName)> Agents)
    : IRequest<Result<int>>;

public sealed class BulkImportAgentsCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<BulkImportAgentsCommand, Result<int>>
{
    public async Task<Result<int>> Handle(BulkImportAgentsCommand cmd, CancellationToken ct)
    {
        var count = await repository.BulkImportAgentsAsync(cmd.Agents, cmd.IdWebsite, ct);
        return Result.Success(count);
    }
}

// â”€â”€ Activate agent website â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ActivateAgentWebsiteCommand(int IdAgent, bool IsTeam) : IRequest<Result>;

public sealed class ActivateAgentWebsiteCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<ActivateAgentWebsiteCommand, Result>
{
    public async Task<Result> Handle(ActivateAgentWebsiteCommand cmd, CancellationToken ct)
    {
        await repository.ActivateAgentWebsiteAsync(cmd.IdAgent, cmd.IsTeam, ct);
        return Result.Success();
    }
}

// â”€â”€ Deactivate agent website â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record DeactivateAgentWebsiteCommand(int IdAgent) : IRequest<Result>;

public sealed class DeactivateAgentWebsiteCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<DeactivateAgentWebsiteCommand, Result>
{
    public async Task<Result> Handle(DeactivateAgentWebsiteCommand cmd, CancellationToken ct)
    {
        await repository.DeactivateAgentWebsiteAsync(cmd.IdAgent, ct);
        return Result.Success();
    }
}

// â”€â”€ Save agent homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveAgentHomePageTemplateCommand(int IdAgent, JsonElement Template)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"agent-hptemplates:{IdAgent}"];
}

public sealed class SaveAgentHomePageTemplateCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<SaveAgentHomePageTemplateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveAgentHomePageTemplateCommand cmd, CancellationToken ct)
    {
        var id = await repository.SaveAgentHomePageTemplateAsync(cmd.IdAgent, cmd.Template.GetRawText(), ct);
        return Result.Success(id);
    }
}

// â”€â”€ Set active agent homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetActiveAgentHomePageTemplateCommand(int IdAgent, int IdTemplate)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"agent-hptemplates:{IdAgent}"];
}

public sealed class SetActiveAgentHomePageTemplateCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<SetActiveAgentHomePageTemplateCommand, Result>
{
    public async Task<Result> Handle(SetActiveAgentHomePageTemplateCommand cmd, CancellationToken ct)
    {
        await repository.SetActiveAgentHomePageTemplateAsync(cmd.IdAgent, cmd.IdTemplate, ct);
        return Result.Success();
    }
}

// â”€â”€ Remove agent homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record RemoveAgentHomePageTemplateCommand(int IdAgent, int IdTemplate)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"agent-hptemplates:{IdAgent}"];
}

public sealed class RemoveAgentHomePageTemplateCommandHandler(IBrokerAgentRepository repository)
    : IRequestHandler<RemoveAgentHomePageTemplateCommand, Result>
{
    public async Task<Result> Handle(RemoveAgentHomePageTemplateCommand cmd, CancellationToken ct)
    {
        await repository.RemoveAgentHomePageTemplateAsync(cmd.IdAgent, cmd.IdTemplate, ct);
        return Result.Success();
    }
}

