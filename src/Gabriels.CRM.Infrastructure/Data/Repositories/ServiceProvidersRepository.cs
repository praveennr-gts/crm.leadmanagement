using Dapper;
using Gabriels.CRM.Domain.Entities.ServiceProviders;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class ServiceProvidersRepository(IDbConnectionFactory db) : IServiceProvidersRepository
{
    public async Task<IReadOnlyList<ServiceProvider>> GetAllAsync(int idWebsite, string? category, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ServiceProvider>(new CommandDefinition(
            "usp_CRM_GetServiceProviders",
            new { IdWebsite = idWebsite, Category = category },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<ServiceProvider?> GetByIdAsync(int idProvider, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ServiceProvider>(new CommandDefinition(
            "usp_CRM_GetServiceProviderById",
            new { IdProvider = idProvider, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ServiceProviderCategory>> GetCategoriesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ServiceProviderCategory>(new CommandDefinition(
            "usp_CRM_GetServiceProviderCategories",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> AddAsync(string name, string? category, string? phone, string? email, string? website, string? notes, int idWebsite, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition(
            "usp_CRM_AddServiceProvider",
            new { Name = name, Category = category, Phone = phone, Email = email, Website = website, Notes = notes, IdWebsite = idWebsite, IdAppUser = idAppUser },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task UpdateAsync(int idProvider, string name, string? category, string? phone, string? email, string? website, string? notes, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateServiceProvider",
            new { IdProvider = idProvider, Name = name, Category = category, Phone = phone, Email = email, Website = website, Notes = notes },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task DeleteAsync(int idProvider, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteServiceProvider",
            new { IdProvider = idProvider },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ServiceProviderReview>> GetReviewsAsync(int idWebsite, int? idProvider, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ServiceProviderReview>(new CommandDefinition(
            "usp_CRM_GetServiceProviderReviews",
            new { IdWebsite = idWebsite, IdProvider = idProvider },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> AddReviewAsync(int idProvider, int rating, string? comment, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition(
            "usp_CRM_ReviewServiceProvider",
            new { IdProvider = idProvider, Rating = rating, Comment = comment, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

