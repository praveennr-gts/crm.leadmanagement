using Dapper;
using Gabriels.CRM.Domain.Entities.QuickSearch;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class SearchRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ISearchRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<QuickSearchConfiguration> GetQuickSearchConfigurationAsync(
        int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetQuickSearchConfiguration",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var sections = (await multi.ReadAsync<QuickSearchSectionConfiguration>()).ToList();
        var quickLinks = (await multi.ReadAsync<QuickLinkConfiguration>()).ToList();

        return new QuickSearchConfiguration { Sections = sections, QuickLinks = quickLinks };
    }

    public async Task<QuickSearchResult> SearchAsync(string term, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var sections = await conn.QueryAsync<QuickSearchResultSection>(new CommandDefinition(
            "usp_CRM_QuickSearch",
            new { Term = term, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return new QuickSearchResult { Sections = sections.ToList() };
    }
}
