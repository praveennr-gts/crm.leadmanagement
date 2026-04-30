using Dapper;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class MediaCarouselRepository(IDbConnectionFactory db) : IMediaCarouselRepository
{
    public async Task<IReadOnlyList<AgentSlide>> GetAgentSlidesAsync(string? type, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AgentSlide>(new CommandDefinition("usp_CRM_GetAgentSlides",
            new { Type = type, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task ActivateSlidesAsync(string activationJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ActivateSlides",
            new { ActivationJson = activationJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeactivateSlidesAsync(string activationJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeactivateSlides",
            new { ActivationJson = activationJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ReorderSlidesAsync(int id, int index, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ReorderSlides",
            new { Id = id, Index = index, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteSlideAsync(int id, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteSlide",
            new { Id = id, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetSlideSettingsAsync(int id, string? idListing, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetListingSlideSettings",
            new { Id = id, IdListing = idListing, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetSlideSettings",
            new { Id = id, SettingsJson = settingsJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetImageSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetImageSlideSettings",
            new { Id = id, SettingsJson = settingsJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetVideoSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetVideoSlideSettings",
            new { Id = id, SettingsJson = settingsJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AgentSlide>> GetBrokerSlidesAsync(string? type, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AgentSlide>(new CommandDefinition("usp_CRM_GetBrokerSlides",
            new { Type = type, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task ActivateBrokerSlidesAsync(string activationJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ActivateBrokerSlides",
            new { ActivationJson = activationJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeactivateBrokerSlidesAsync(string activationJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeactivateBrokerSlides",
            new { ActivationJson = activationJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<CarouselDisplayOption?> GetDisplayOptionAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<CarouselDisplayOption>(new CommandDefinition("usp_CRM_GetDisplayOption",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetDisplayOptionAsync(string displayJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetDisplayOption",
            new { DisplayJson = displayJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<AutoActivateSetting?> GetAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AutoActivateSetting>(new CommandDefinition("usp_CRM_GetAutoActivateNewListingSlides",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetAutoActivateAsync(bool autoActivate, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_AutoActivateNewListingSlides",
            new { AutoActivate = autoActivate, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task EnableAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_EnableAutoActivateNewListingSlides",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DisableAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DisableAutoActivateNewListingSlides",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<bool> GetHasNewListingsAddedAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<bool>(new CommandDefinition("usp_CRM_GetHasNewListingsBeenAdded",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetHasNewListingsAddedAsync(bool hasNewListings, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetHasNewListingsBeenAdded",
            new { HasNewListingsBeenAdded = hasNewListings, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CheckNewFeedListingsAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CheckNewFeedListings",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<VideoLocation>> GetVideoLocationsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<VideoLocation>(new CommandDefinition("usp_CRM_GetVideoLocations",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<CarouselVideo>> GetVideosByLocationAsync(int? idRegion, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<CarouselVideo>(new CommandDefinition("usp_CRM_GetVideosByLocation",
            new { IdRegion = idRegion, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }
}
