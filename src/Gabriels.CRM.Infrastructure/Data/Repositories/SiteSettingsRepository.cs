using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class SiteSettingsRepository(IDbConnectionFactory db) : ISiteSettingsRepository
{
    public async Task<string?> GetAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetSiteSettings",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateAsync(int idAppUser, int idWebsite, string settingsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateSiteSettings",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite, SettingsJson = settingsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetContextSettingsAsync(int idAppUser, int idWebsite, int idContext, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetContextSettings",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite, IdContext = idContext }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateContextSettingsAsync(int idAppUser, int idWebsite, int idContext, string settingsJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateContextSettings",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite, IdContext = idContext, SettingsJson = settingsJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetNotificationPreferencesAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetNotificationPreferences",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateNotificationPreferencesAsync(int idAppUser, int idWebsite, string preferencesJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateNotificationPreferences",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite, PreferencesJson = preferencesJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetQuickLinksAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetQuickLinks",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateQuickLinksAsync(int idAppUser, int idWebsite, string quickLinksJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateQuickLinks",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite, QuickLinksJson = quickLinksJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetUserConfigurationAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetUserConfiguration",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetDefaultConfigurationAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetDefaultConfiguration",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
