using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Teams;
using Gabriels.CRM.Domain.Entities.Users;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IUsersRepository
{
    // ── Own profile ────────────────────────────────────────────────────────
    Task<ApplicationUser?> GetApplicationUserAsync(int idAppUser, CancellationToken ct = default);
    Task UpdateApplicationUserAsync(int idAppUser, string profileJson, CancellationToken ct = default);
    Task ChangePasswordAsync(int idAppUser, string currentPassword, string newPassword, CancellationToken ct = default);
    Task SetHelpVisibilityAsync(int idAppUser, bool visible, CancellationToken ct = default);

    // ── Context ────────────────────────────────────────────────────────────
    Task<Context?> GetContextDataAsync(int idAppUser, CancellationToken ct = default);
    Task SetContextDataAsync(int idAppUser, string contextJson, CancellationToken ct = default);
    Task<AppUser?> GetAgentContactInfoAsync(int idAppUser, CancellationToken ct = default);
    Task<UtilityServiceContext?> GetUtilityServiceContextAsync(int idWebsite, CancellationToken ct = default);

    // ── Pipeline ───────────────────────────────────────────────────────────
    Task<SalesPipeline?> GetSalesPipelineInfoAsync(int idAppUser, CancellationToken ct = default);
    Task<RentalsPipeline?> GetRentalsPipelineInfoAsync(int idAppUser, CancellationToken ct = default);

    // ── Subscriptions ──────────────────────────────────────────────────────
    Task<IReadOnlyList<UserSubscription>> GetActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<RecurringPayment>> GetRecurringPaymentsAsync(int idWebsite, CancellationToken ct = default);

    // ── Domain management ──────────────────────────────────────────────────
    Task<AgentDomain?> GetDomainNameAsync(int idWebsite, CancellationToken ct = default);
    Task SetDomainNameAsync(int idWebsite, string domainName, CancellationToken ct = default);
    Task<DomainStatus?> GetDomainStatusAsync(int idWebsite, CancellationToken ct = default);

    // ── Feedback ───────────────────────────────────────────────────────────
    Task<bool> IsFeedbackDisplayedAsync(int idAppUser, string product, CancellationToken ct = default);
    Task SaveFeedbackAsync(int idAppUser, string product, int rating, string? comment, CancellationToken ct = default);

    // ── Data link ─────────────────────────────────────────────────────────
    Task<bool> IsDataLinkCompletedAsync(int idAppUser, CancellationToken ct = default);
    Task CloseDataLinkModalAsync(int idAppUser, CancellationToken ct = default);
    Task SendDataLinkNotCompletedEmailAsync(int idAppUser, CancellationToken ct = default);
    Task ResendVerificationEmailAsync(int idAppUser, CancellationToken ct = default);

    // ── SSO / CMS ──────────────────────────────────────────────────────────
    Task<string?> GetSsoRedirectUrlAsync(int idWebsite, string provider, CancellationToken ct = default);
    Task<string?> GetCmsWebsiteRedirectUrlAsync(int idWebsite, CancellationToken ct = default);
    Task SendSsoLoginDataAsync(int idAppUser, string provider, string? targetUrl, CancellationToken ct = default);

    // ── Welcome cards ──────────────────────────────────────────────────────
    Task SendWelcomeCardAsync(int idUser, CancellationToken ct = default);

    // ── Messages ───────────────────────────────────────────────────────────
    Task<IReadOnlyList<UserMessage>> GetMessagesAsync(int idAppUser, CancellationToken ct = default);
    Task PushMessageAsync(int idAppUser, int idRecipient, string message, CancellationToken ct = default);
    Task PushLeadSmsMessageAsync(int idAppUser, int idLead, string message, CancellationToken ct = default);

    // ── Agent lookups ──────────────────────────────────────────────────────
    Task<IReadOnlyList<AppUser>> GetAgentsBySearchTermAsync(int idWebsite, string? searchTerm, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetCompanyAgentsBySearchTermAsync(int idWebsite, string? searchTerm, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByTeamAsync(int idWebsite, int idTeam, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByTeamLeaderAsync(int idWebsite, int idLeader, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByAccountDataAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByRegionAsync(int idWebsite, int idRegion, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByRoleAsync(int idWebsite, int idRole, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsForReportFilterAsync(int idWebsite, CancellationToken ct = default);
    Task<AppUser?> GetAgentByMlsOrEmailAsync(int idWebsite, string query, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsByIdsAsync(int idWebsite, int[] idUsers, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAgentsWithOrWithoutAccountsAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetBrokerAgentsWithOrWithoutAccountsAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetDEClearingCenterUsersAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetDECityRealtyUsersAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetDEAllUsersAsync(int idWebsite, CancellationToken ct = default);

    // ── Teams ──────────────────────────────────────────────────────────────
    Task<IReadOnlyList<Team>> GetTeamsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<TeamAgent>> GetTeamAgentsAsync(int idWebsite, int idTeam, CancellationToken ct = default);

    // ── Regions / offices / roles ──────────────────────────────────────────
    Task<IReadOnlyList<Region>> GetRegionsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Region>> GetRegionsByTermAsync(int idWebsite, string term, CancellationToken ct = default);
    Task<IReadOnlyList<Office>> GetOfficesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Office>> GetOfficesByTermAsync(int idWebsite, string term, CancellationToken ct = default);
    Task<IReadOnlyList<UserRole>> GetRolesByTermAsync(int idWebsite, string term, CancellationToken ct = default);

    // ── Admin ──────────────────────────────────────────────────────────────
    Task<PagedResult<User>> GetAllUsersAsync(int page, int pageSize, CancellationToken ct = default);
    Task<User?> GetUserByIdAsync(int idUser, CancellationToken ct = default);
    Task<int> CreateUserAsync(string firstName, string lastName, string email, string? role, CancellationToken ct = default);
    Task DeleteUserAsync(int idUser, CancellationToken ct = default);
    Task<IReadOnlyList<UserRole>> GetUserRolesAsync(CancellationToken ct = default);
    Task UpdateBulkUserStatusAsync(int[] idUsers, int status, CancellationToken ct = default);
    Task<bool> CanLoginAsAsync(int idAppUser, int idTargetUser, CancellationToken ct = default);
    Task<bool> AllowSiteSetupAsync(int idLead, int idWebsite, CancellationToken ct = default);

    // ── Auth tokens ────────────────────────────────────────────────────────
    Task<TempAuthToken?> GetTempAuthTokenAsync(int idAppUser, CancellationToken ct = default);
    Task<bool> IsValidExchangeAccountAsync(string email, CancellationToken ct = default);

    // ── Static / registration ──────────────────────────────────────────────
    Task<string?> GetStaticPageAsync(string? page, CancellationToken ct = default);
    Task<int> RegisterCityHomesUserAsync(string registrationJson, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerDocumentType>> GetCustomerDocumentTypesAsync(CancellationToken ct = default);

    // ── Password reset ─────────────────────────────────────────────────────
    Task<bool> ValidateResetTokenAsync(string token, CancellationToken ct = default);
    Task RequestPasswordResetAsync(string email, CancellationToken ct = default);
}
