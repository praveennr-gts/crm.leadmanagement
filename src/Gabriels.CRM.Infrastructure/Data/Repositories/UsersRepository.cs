using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Teams;
using Gabriels.CRM.Domain.Entities.Users;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class UsersRepository(IDbConnectionFactory db) : IUsersRepository
{
    // ── Own profile ────────────────────────────────────────────────────────

    public async Task<ApplicationUser?> GetApplicationUserAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ApplicationUser>(new CommandDefinition(
            "usp_CRM_GetApplicationUser",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task UpdateApplicationUserAsync(int idAppUser, string profileJson, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateApplicationUser",
            new { IdAppUser = idAppUser, ProfileJson = profileJson },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task ChangePasswordAsync(int idAppUser, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ChangePassword",
            new { IdAppUser = idAppUser, CurrentPassword = currentPassword, NewPassword = newPassword },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SetHelpVisibilityAsync(int idAppUser, bool visible, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetHelpVisibility",
            new { IdAppUser = idAppUser, Visible = visible },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Context ────────────────────────────────────────────────────────────

    public async Task<Context?> GetContextDataAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Context>(new CommandDefinition(
            "usp_CRM_GetContextData",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SetContextDataAsync(int idAppUser, string contextJson, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetContextData",
            new { IdAppUser = idAppUser, ContextJson = contextJson },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<AppUser?> GetAgentContactInfoAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentContactInfo",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<UtilityServiceContext?> GetUtilityServiceContextAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<UtilityServiceContext>(new CommandDefinition(
            "usp_CRM_GetUtilityServiceContext",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Pipeline ───────────────────────────────────────────────────────────

    public async Task<SalesPipeline?> GetSalesPipelineInfoAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<SalesPipeline>(new CommandDefinition(
            "usp_CRM_GetSalesPipelineInfo",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<RentalsPipeline?> GetRentalsPipelineInfoAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<RentalsPipeline>(new CommandDefinition(
            "usp_CRM_GetRentalsPipelineInfo",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Subscriptions ──────────────────────────────────────────────────────

    public async Task<IReadOnlyList<UserSubscription>> GetActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<UserSubscription>(new CommandDefinition(
            "usp_CRM_GetUserActiveSubscriptions",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<RecurringPayment>> GetRecurringPaymentsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<RecurringPayment>(new CommandDefinition(
            "usp_CRM_GetAppUserRecurringPayments",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Domain management ──────────────────────────────────────────────────

    public async Task<AgentDomain?> GetDomainNameAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AgentDomain>(new CommandDefinition(
            "usp_CRM_GetAgentWebsiteDomainName",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SetDomainNameAsync(int idWebsite, string domainName, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetAgentWebsiteDomainName",
            new { IdWebsite = idWebsite, DomainName = domainName },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<DomainStatus?> GetDomainStatusAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<DomainStatus>(new CommandDefinition(
            "usp_CRM_GetAgentWebsiteDomainStatus",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Feedback ───────────────────────────────────────────────────────────

    public async Task<bool> IsFeedbackDisplayedAsync(int idAppUser, string product, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsDisplayFeedbackModelByProduct",
            new { IdAppUser = idAppUser, Product = product },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SaveFeedbackAsync(int idAppUser, string product, int rating, string? comment, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveFeedback",
            new { IdAppUser = idAppUser, Product = product, Rating = rating, Comment = comment },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Data link ─────────────────────────────────────────────────────────

    public async Task<bool> IsDataLinkCompletedAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsDataLinkCompleted",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task CloseDataLinkModalAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_CloseDataLinkModal",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SendDataLinkNotCompletedEmailAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendDataLinkNotCompletedEmail",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task ResendVerificationEmailAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ResendVerificationEmail",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── SSO / CMS ──────────────────────────────────────────────────────────

    public async Task<string?> GetSsoRedirectUrlAsync(int idWebsite, string provider, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetSSORedirectUrl",
            new { IdWebsite = idWebsite, Provider = provider },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<string?> GetCmsWebsiteRedirectUrlAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetCMSWebsiteRedirectUrl",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SendSsoLoginDataAsync(int idAppUser, string provider, string? targetUrl, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendSSOLoginData",
            new { IdAppUser = idAppUser, Provider = provider, TargetUrl = targetUrl },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Welcome cards ──────────────────────────────────────────────────────

    public async Task SendWelcomeCardAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendWelcomeCard",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Messages ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<UserMessage>> GetMessagesAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<UserMessage>(new CommandDefinition(
            "usp_CRM_GetAllMessages",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task PushMessageAsync(int idAppUser, int idRecipient, string message, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_PushMessage",
            new { IdAppUser = idAppUser, IdRecipient = idRecipient, Message = message },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task PushLeadSmsMessageAsync(int idAppUser, int idLead, string message, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_PushLeadSMSMessage",
            new { IdAppUser = idAppUser, IdLead = idLead, Message = message },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Agent lookups ──────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AppUser>> GetAgentsBySearchTermAsync(int idWebsite, string? searchTerm, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsBySearchTerm",
            new { IdWebsite = idWebsite, SearchTerm = searchTerm },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetCompanyAgentsBySearchTermAsync(int idWebsite, string? searchTerm, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetCompanyAgentsBySearchTerm",
            new { IdWebsite = idWebsite, SearchTerm = searchTerm },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByTeamAsync(int idWebsite, int idTeam, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsByTeam",
            new { IdWebsite = idWebsite, IdTeam = idTeam },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByTeamLeaderAsync(int idWebsite, int idLeader, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsByTeamLeader",
            new { IdWebsite = idWebsite, IdLeader = idLeader },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByAccountDataAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsByAccountData",
            new { IdWebsite = idWebsite, Term = term, IdRegion = idRegion, IdOffice = idOffice, IdRole = idRole },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByRegionAsync(int idWebsite, int idRegion, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsByIdRegion",
            new { IdWebsite = idWebsite, IdRegion = idRegion },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByRoleAsync(int idWebsite, int idRole, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsByIdRole",
            new { IdWebsite = idWebsite, IdRole = idRole },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsForReportFilterAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsForReportFilter",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<AppUser?> GetAgentByMlsOrEmailAsync(int idWebsite, string query, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentByIdMLSOrEmail",
            new { IdWebsite = idWebsite, Query = query },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsByIdsAsync(int idWebsite, int[] idUsers, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetApplicationUsersByIds",
            new { IdWebsite = idWebsite, IdUsers = string.Join(",", idUsers) },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetAgentsWithOrWithoutAccountsAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetAgentsWithOrWithoutUserAccounts",
            new { IdWebsite = idWebsite, Term = term, IdRegion = idRegion, IdOffice = idOffice, IdRole = idRole },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetBrokerAgentsWithOrWithoutAccountsAsync(int idWebsite, string? term, int? idRegion, int? idOffice, int? idRole, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetBrokerAgentsWithOrWithoutUserAccounts",
            new { IdWebsite = idWebsite, Term = term, IdRegion = idRegion, IdOffice = idOffice, IdRole = idRole },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetDEClearingCenterUsersAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetDEClearingCenterUsers",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetDECityRealtyUsersAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetDECityRealtyUsers",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AppUser>> GetDEAllUsersAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetDECityRealtyAndClearingCenterUsers",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Teams ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<Team>> GetTeamsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<Team>(new CommandDefinition(
            "usp_CRM_GetTeams",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<TeamAgent>> GetTeamAgentsAsync(int idWebsite, int idTeam, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<TeamAgent>(new CommandDefinition(
            "usp_CRM_GetTeamAgentsByTeamId",
            new { IdWebsite = idWebsite, IdTeam = idTeam },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Regions / offices / roles ──────────────────────────────────────────

    public async Task<IReadOnlyList<Region>> GetRegionsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<Region>(new CommandDefinition(
            "usp_CRM_GetRegions",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Region>> GetRegionsByTermAsync(int idWebsite, string term, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<Region>(new CommandDefinition(
            "usp_CRM_GetRegionsBySearchTerm",
            new { IdWebsite = idWebsite, Term = term },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Office>> GetOfficesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<Office>(new CommandDefinition(
            "usp_CRM_GetOfficesForReassign",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Office>> GetOfficesByTermAsync(int idWebsite, string term, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<Office>(new CommandDefinition(
            "usp_CRM_GetOfficesBySearchTerm",
            new { IdWebsite = idWebsite, Term = term },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<UserRole>> GetRolesByTermAsync(int idWebsite, string term, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<UserRole>(new CommandDefinition(
            "usp_CRM_GetRolesBySearchTerm",
            new { IdWebsite = idWebsite, Term = term },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Admin ──────────────────────────────────────────────────────────────

    public async Task<PagedResult<User>> GetAllUsersAsync(int page, int pageSize, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetUsers",
            new { Page = page, PageSize = pageSize },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        var items = (await multi.ReadAsync<User>()).AsList();
        var total = await multi.ReadFirstOrDefaultAsync<int>();
        return new PagedResult<User> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<User?> GetUserByIdAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(new CommandDefinition(
            "usp_CRM_GetUserById",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<int> CreateUserAsync(string firstName, string lastName, string email, string? role, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateUser",
            new { FirstName = firstName, LastName = lastName, Email = email, Role = role },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task DeleteUserAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeactivateUser",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<UserRole>> GetUserRolesAsync(CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<UserRole>(new CommandDefinition(
            "usp_CRM_GetUserRoles",
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task UpdateBulkUserStatusAsync(int[] idUsers, int status, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateBulkUserStatus",
            new { IdUsers = string.Join(",", idUsers), Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<bool> CanLoginAsAsync(int idAppUser, int idTargetUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_CanLoginAs",
            new { IdAppUser = idAppUser, IdTargetUser = idTargetUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<bool> AllowSiteSetupAsync(int idLead, int idWebsite, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_AllowSiteSetup",
            new { IdLead = idLead, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Auth tokens ────────────────────────────────────────────────────────

    public async Task<TempAuthToken?> GetTempAuthTokenAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<TempAuthToken>(new CommandDefinition(
            "usp_CRM_GetTempAuthToken",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<bool> IsValidExchangeAccountAsync(string email, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsValidExchangeServerAccount",
            new { Email = email },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    // ── Static / registration ──────────────────────────────────────────────

    public async Task<string?> GetStaticPageAsync(string? page, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetStaticPage",
            new { Page = page },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<int> RegisterCityHomesUserAsync(string registrationJson, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_RegisterCityHomesUser",
            new { RegistrationJson = registrationJson },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CustomerDocumentType>> GetCustomerDocumentTypesAsync(CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        var rows = await conn.QueryAsync<CustomerDocumentType>(new CommandDefinition(
            "usp_CRM_GetCustomerDocumentTypes",
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Password reset ─────────────────────────────────────────────────────

    public async Task<bool> ValidateResetTokenAsync(string token, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_ValidatePasswordResetToken",
            new { Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task RequestPasswordResetAsync(string email, CancellationToken ct = default)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RequestPasswordReset",
            new { Email = email },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}


