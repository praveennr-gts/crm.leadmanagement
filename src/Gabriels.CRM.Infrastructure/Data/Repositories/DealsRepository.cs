using Dapper;
using Gabriels.CRM.Domain.Entities.Deals;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class DealsRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IDealsRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<Deal>> GetDealsAsync(DealFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Deal>(new CommandDefinition(
            "usp_CRM_GetDeals",
            new
            {
                filter.IdAppUser,
                filter.IdContact,
                filter.Status,
                From = filter.From?.ToString("yyyy-MM-dd"),
                To = filter.To?.ToString("yyyy-MM-dd")
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Deal>> GetDealsByLeadAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Deal>(new CommandDefinition(
            "usp_CRM_GetDealsByLead",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<Deal?> GetDealByIdAsync(int idDeal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Deal>(new CommandDefinition(
            "usp_CRM_GetDealById",
            new { IdDeal = idDeal },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddDealAsync(Deal deal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddDeal",
            new
            {
                deal.IdLead,
                deal.IdDealType,
                deal.IdDealStatus,
                deal.IdDealSide,
                deal.ContractPrice,
                deal.CommissionBuy,
                deal.ClosingDate
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateDealAsync(Deal deal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateDeal",
            new
            {
                deal.IdDeal,
                deal.IdLead,
                deal.IdDealType,
                deal.IdDealStatus,
                deal.IdDealSide,
                deal.ContractPrice,
                deal.CommissionBuy,
                deal.ClosingDate
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteDealAsync(int idDeal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteDeal",
            new { IdDeal = idDeal },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<DealType>> GetDealTypesStatusesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<DealType>(new CommandDefinition(
            "usp_CRM_GetDealTypesStatuses",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<DealSide>> GetDealSidesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<DealSide>(new CommandDefinition(
            "usp_CRM_GetDealSides",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Deal>> GetTestimonialsAsync(int idDeal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Deal>(new CommandDefinition(
            "usp_CRM_GetTestimonials",
            new { IdDeal = idDeal },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task RequestTestimonialAsync(int idDeal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RequestTestimonial",
            new { IdDeal = idDeal },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ResendTestimonialAsync(int idDeal, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ResendTestimonial",
            new { IdDeal = idDeal },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
