using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

public sealed class BrokerAgentsFilter
{
    public int IdWebsite { get; init; }
    public string? Search { get; init; }
    public int? IdOffice { get; init; }
    public bool? IsActive { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public interface IBrokerAgentRepository
{
    Task<PagedResult<Agent>> GetAgentsAsync(BrokerAgentsFilter filter, CancellationToken ct = default);
    Task<Agent?> GetAgentByIdAsync(int idAgent, CancellationToken ct = default);
    Task<int> AddAgentAsync(Agent agent, string email, bool createWebsite, bool sendWelcomeEmail, CancellationToken ct = default);
    Task UpdateAgentAsync(Agent agent, CancellationToken ct = default);
    Task RemoveAgentAsync(int idAgent, CancellationToken ct = default);
    Task<AgentStats?> GetAgentStatsAsync(int idAgent, DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<PagedResult<Listing>> GetAgentListingsAsync(int idAgent, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<Contact>> GetAgentContactsAsync(int idAgent, int page, int pageSize, CancellationToken ct = default);
    Task UpdateAgentTerritoryAsync(int idAgent, string[] zipCodes, string[]? counties, CancellationToken ct = default);
    Task ReassignAgentOfficeAsync(int idAgent, int idOffice, CancellationToken ct = default);
    Task<int> BulkImportAgentsAsync(IEnumerable<(string FirstName, string LastName, string Email, string? LicenseNumber, string? OfficeName)> agents, int idWebsite, CancellationToken ct = default);
    Task<string?> GetAgentWebsiteDefaultPayloadAsync(int idWebsite, CancellationToken ct = default);
    Task ActivateAgentWebsiteAsync(int idAgent, bool isTeam, CancellationToken ct = default);
    Task DeactivateAgentWebsiteAsync(int idAgent, CancellationToken ct = default);
    Task<string?> GetAgentWebsitePlanAsync(int idAgent, CancellationToken ct = default);
    Task<IReadOnlyList<HomePageTemplate>> GetAgentHomePageTemplatesAsync(int idAgent, int? idCategory, CancellationToken ct = default);
    Task<HomePageTemplate?> GetAgentHomePageTemplateByIdAsync(int idAgent, int idTemplate, CancellationToken ct = default);
    Task<int> SaveAgentHomePageTemplateAsync(int idAgent, string templateJson, CancellationToken ct = default);
    Task SetActiveAgentHomePageTemplateAsync(int idAgent, int idTemplate, CancellationToken ct = default);
    Task RemoveAgentHomePageTemplateAsync(int idAgent, int idTemplate, CancellationToken ct = default);
    Task<HomePageTemplate?> GetActiveAgentHomePageTemplateAsync(int idAgent, CancellationToken ct = default);
}
