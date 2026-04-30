using Dapper;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class ContentManagementRepository(IDbConnectionFactory db) : IContentManagementRepository
{
    public async Task<IReadOnlyList<ContentSection>> GetSectionsAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ContentSection>(new CommandDefinition("usp_CRM_GetContentSections",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetSectionsAsync(string sectionsJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetContentSections",
            new { SectionsJson = sectionsJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetSectionStatusAsync(int id, bool active, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetContentSectionStatus",
            new { Id = id, Active = active, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CustomTile>> GetCustomTilesAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<CustomTile>(new CommandDefinition("usp_CRM_GetContentCustomTiles",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetCustomTilesAsync(string tilesJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetContentCustomTiles",
            new { TilesJson = tilesJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ReorderTilesAsync(int id, int index, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ReorderTiles",
            new { Id = id, Index = index, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<PropertyWidget>> GetPropertyWidgetsAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PropertyWidget>(new CommandDefinition("usp_CRM_GetContentPropertyWidgets",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetPropertyWidgetsAsync(string widgetsJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetContentPropertyWidgets",
            new { WidgetsJson = widgetsJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CustomContent>> GetCustomContentAsync(int? contentId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<CustomContent>(new CommandDefinition("usp_CRM_GetCustomContent",
            new { ContentId = contentId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetCustomContentAsync(string customContentJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SaveCustomContent",
            new { CustomContentJson = customContentJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetCustomContentStatusAsync(string customContentJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SaveCustomContentStatus",
            new { CustomContentJson = customContentJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<AboutUs?> GetAboutUsAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AboutUs>(new CommandDefinition("usp_CRM_GetAboutUs",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetAboutUsAsync(string? title, string? text, string? backgroundImageUrl, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetAboutUs",
            new { Title = title, Text = text, BackgroundImageUrl = backgroundImageUrl, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
