using Dapper;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class NavigationRepository(IDbConnectionFactory db) : INavigationRepository
{
    public async Task<IReadOnlyList<NavigationPage>> GetNavigationAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<NavigationPage>(new CommandDefinition("usp_CRM_GetNavigation",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task SaveNavigationAsync(string currentPages, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SaveNavigation",
            new { CurrentPages = currentPages, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Testimonial>> GetTestimonialsAsync(int? testimonialId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<Testimonial>(new CommandDefinition("usp_CRM_GetTestimonials",
            new { TestimonialId = testimonialId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> SaveTestimonialAsync(string testimonialJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_SaveTestimonial",
            new { TestimonialJson = testimonialJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task RemoveTestimonialAsync(int testimonialId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_RemoveTestimonial",
            new { TestimonialId = testimonialId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<PressItem>> GetPressAsync(int? pressId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PressItem>(new CommandDefinition("usp_CRM_GetPress",
            new { PressId = pressId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> SavePressAsync(string pressJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_SavePress",
            new { PressJson = pressJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task RemovePressAsync(int pressId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_RemovePress",
            new { PressId = pressId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CustomPage>> GetCustomPagesAsync(int? pageId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<CustomPage>(new CommandDefinition("usp_CRM_GetCustomPage",
            new { PageId = pageId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<LibrarySource>> GetLibrarySourcesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<LibrarySource>(new CommandDefinition("usp_CRM_GetLibrarySources",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> SaveCustomPageAsync(string customPageJson, bool withResponse, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_SaveCustomPage",
            new { CustomPageJson = customPageJson, WithResponse = withResponse, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SaveAllCustomPagesAsync(string customPagesJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SaveAllCustomPages",
            new { CustomPagesJson = customPagesJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task RemoveCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_RemoveCustomPage",
            new { PageId = pageId, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ActivateCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_EnableCustomPage",
            new { PageId = pageId, Active = true, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeactivateCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_EnableCustomPage",
            new { PageId = pageId, Active = false, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<PageMeta?> GetCustomPageMetaAsync(int pageId, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<PageMeta>(new CommandDefinition("usp_CRM_GetCustomPageMeta",
            new { PageId = pageId, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetCustomPageMetaAsync(int pageId, string meta, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_SetCustomPageMeta",
            new { PageId = pageId, Meta = meta, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
