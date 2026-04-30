using Dapper;
using Gabriels.CRM.Domain.Entities.Utility;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class UtilityRepository(IDbConnectionFactory db) : IUtilityRepository
{
    public async Task<string?> PreviewEmailTemplateAsync(int? idTemplate, int? idContact, string? html, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_PreviewEmailTemplate",
            new { IdTemplate = idTemplate, IdContact = idContact, Html = html, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> PreviewGeneratedTemplateAsync(int? idTemplate, int? idContact, string? html, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_PreviewGeneratedTemplate",
            new { IdTemplate = idTemplate, IdContact = idContact, Html = html, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<CampaignEmailPreview?> GetCampaignEmailByIdAsync(int idCampaignEmail, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<CampaignEmailPreview>(new CommandDefinition("usp_CRM_GetCampaignEmailById",
            new { IdCampaignEmail = idCampaignEmail, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GenerateTemplateAsync(int idTemplate, int? idContact, string? dataJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GenerateTemplate",
            new { IdTemplate = idTemplate, IdContact = idContact, DataJson = dataJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ProcessPdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ProcessPdfBrochure",
            new { IdListing = idListing, OptionsJson = optionsJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task EmailPdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_EmailPdfBrochure",
            new { IdListing = idListing, OptionsJson = optionsJson, IdWebsite = idWebsite, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SharePdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SharePdfBrochure",
            new { IdListing = idListing, OptionsJson = optionsJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task TempStorePdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_TempStorePdfBrochure",
            new { IdListing = idListing, OptionsJson = optionsJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> ConvertToImageAsync(string html, string? optionsJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_ConvertToImage",
            new { Html = html, OptionsJson = optionsJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SendTestEmailAsync(string toEmail, int idTemplate, int? idContact, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SendTestEmail",
            new { ToEmail = toEmail, IdTemplate = idTemplate, IdContact = idContact, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<DomainCheckResult>> CheckDomainNamesAsync(string[] domainNames, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<DomainCheckResult>(new CommandDefinition("usp_CRM_CheckDomainNames",
            new { DomainNames = string.Join(",", domainNames), IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<SocialCounts?> GetCampaignSocialCountsAsync(int idCampaign, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<SocialCounts>(new CommandDefinition("usp_CRM_GetCampaignSocialCounts",
            new { IdCampaign = idCampaign, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> PreviewListingAlertResultsAsync(string filtersJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_PreviewListingAlertResults",
            new { FiltersJson = filtersJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SubmitMarketingRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SubmitMarketingRequest",
            new { RequestJson = requestJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CompleteBetaSiteCmsSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CompleteBetaSiteCMSSetup",
            new { IdWebsite = idWebsite, OptionsJson = optionsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CompleteBetaSiteSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CompleteBetaSiteSetup",
            new { IdWebsite = idWebsite, OptionsJson = optionsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ConfigureAdminSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ConfigureAdminSetup",
            new { IdWebsite = idWebsite, OptionsJson = optionsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<int> GenerateIdWebsiteAsync(int idWebsite, string? optionsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_GenerateIdWebsite",
            new { IdWebsite = idWebsite, OptionsJson = optionsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
