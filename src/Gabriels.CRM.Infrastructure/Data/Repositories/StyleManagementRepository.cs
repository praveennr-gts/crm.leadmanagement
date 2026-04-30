using Dapper;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class StyleManagementRepository(IDbConnectionFactory db) : IStyleManagementRepository
{
    public async Task<IReadOnlyList<ColorOption>> GetCustomColorsAsync(int? idCollection, int? idHeaderStyle, bool? isTopPick, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ColorOption>(new CommandDefinition("usp_CRM_GetCustomColorOptions",
            new { IdCollection = idCollection, IdHeaderStyle = idHeaderStyle, IsTopPick = isTopPick, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetColorSetAsync(string colorSet, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetColorSet",
            new { ColorSet = colorSet, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<FontOption>> GetFontsAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<FontOption>(new CommandDefinition("usp_CRM_GetFonts",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SetFontsAsync(string? primaryFont, string? secondaryFont, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetFonts",
            new { PrimaryFont = primaryFont, SecondaryFont = secondaryFont, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ColorCollection>> GetColorCollectionsAsync(int? idCollection, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ColorCollection>(new CommandDefinition("usp_CRM_GetColorCollections",
            new { IdCollection = idCollection, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<HeaderStyle>> GetColorHeaderStylesAsync(int? idCollection, int? idHeaderStyle, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<HeaderStyle>(new CommandDefinition("usp_CRM_GetColorHeaderStyles",
            new { IdCollection = idCollection, IdHeaderStyle = idHeaderStyle, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }
}
