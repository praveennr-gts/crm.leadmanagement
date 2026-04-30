using Dapper;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Shared.Results;
using MapsterMapper;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class ListingRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts,
    IMapper mapper) : IListingRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<Listing?> GetByIdAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetListingById",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return result is null ? null : mapper.Map<Listing>((object)result);
    }

    public async Task<Listing?> GetByMlsNumberAsync(string mlsNumber, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetListingByMlsNumber",
            new { MlsNumber = mlsNumber, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return result is null ? null : mapper.Map<Listing>((object)result);
    }

    public async Task<PagedResult<Listing>> SearchAsync(ListingSearchFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_SearchListings",
            new
            {
                filter.IdWebsite,
                filter.Query,
                filter.Status,
                filter.Channel,
                filter.PropertyType,
                filter.MinPrice,
                filter.MaxPrice,
                filter.IdAgent,
                filter.Page,
                filter.PageSize
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var listings = (await multi.ReadAsync<dynamic>()).Select(r => mapper.Map<Listing>((object)r)).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();
        return PagedResult<Listing>.Create(listings, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<int> CreateAsync(Listing listing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateListing",
            new
            {
                listing.IdWebsite,
                listing.MlsNumber,
                listing.Address,
                listing.City,
                listing.State,
                listing.Zip,
                listing.ListPrice,
                listing.Bedrooms,
                listing.Bathrooms,
                listing.SqFt,
                listing.PropertyType,
                listing.Status,
                listing.Channel,
                listing.IdAgent,
                listing.ListDate
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateAsync(Listing listing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListing",
            new
            {
                listing.IdListing,
                listing.ListPrice,
                listing.SoldPrice,
                listing.Status,
                listing.Channel,
                listing.IdAgent,
                listing.SoldDate
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteListing",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Lookup / search support ────────────────────────────────────────────

    public async Task<ListingSearchFilters?> GetSearchFiltersAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingSearchFilters>(new CommandDefinition(
            "usp_CRM_GetListingSearchFilters",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<TypeMultimedia>> GetMultimediaAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<TypeMultimedia>(new CommandDefinition(
            "usp_CRM_GetListingMultimedia",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<MarketPulseData?> GetMarketPulseDataAsync(string? city, string? zip, string? propertyType, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<MarketPulseData>(new CommandDefinition(
            "usp_CRM_GetMarketPulseData",
            new { City = city, Zip = zip, PropertyType = propertyType, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<ListingImpressionsReportData?> GetImpressionsReportAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingImpressionsReportData>(new CommandDefinition(
            "usp_CRM_GetListingImpressionsReportData",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<RegionalCorporateAddress?> GetRegionalCorporateAddressAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<RegionalCorporateAddress>(new CommandDefinition(
            "usp_CRM_GetRegionalCorporateAddress",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task EnhanceListingAsync(int idListing, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_EnhanceListing",
            new { IdListing = idListing, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Notes ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ListingNote>> GetNotesAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingNote>(new CommandDefinition(
            "usp_CRM_GetListingNotes",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> AddNoteAsync(int idListing, string note, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddListingNote",
            new { IdListing = idListing, Note = note, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateNoteAsync(int idNote, string note, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListingNote",
            new { IdNote = idNote, Note = note },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteNoteAsync(int idNote, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteListingNote",
            new { IdNote = idNote },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Expenses ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ListingExpense>> GetExpensesAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingExpense>(new CommandDefinition(
            "usp_CRM_GetListingExpenses",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> AddExpenseAsync(int idListing, int idCategory, string description, decimal amount, DateOnly date, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddListingExpense",
            new { IdListing = idListing, IdCategory = idCategory, Description = description, Amount = amount, Date = date },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteExpenseAsync(int idExpense, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteListingExpense",
            new { IdExpense = idExpense },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ListingExpenseCategory>> GetExpenseCategoriesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingExpenseCategory>(new CommandDefinition(
            "usp_CRM_GetListingExpenseCategories",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Showings ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ListingShowing>> GetShowingsAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingShowing>(new CommandDefinition(
            "usp_CRM_GetListingShowings",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<ListingShowing>> GetAllShowingsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingShowing>(new CommandDefinition(
            "usp_CRM_GetAllShowings",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> AddShowingAsync(int idListing, int? idContact, string? contactName, string? contactEmail, string? contactPhone, DateTimeOffset showingTime, string? notes, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddShowing",
            new { IdListing = idListing, IdContact = idContact, ContactName = contactName, ContactEmail = contactEmail, ContactPhone = contactPhone, ShowingTime = showingTime, Notes = notes, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateShowingAsync(int idShowing, int? idContact, string? contactName, string? contactEmail, string? contactPhone, DateTimeOffset showingTime, string? notes, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateShowing",
            new { IdShowing = idShowing, IdContact = idContact, ContactName = contactName, ContactEmail = contactEmail, ContactPhone = contactPhone, ShowingTime = showingTime, Notes = notes },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteShowingAsync(int idShowing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteShowing",
            new { IdShowing = idShowing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ShowingAgent>> GetShowingAgentsAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ShowingAgent>(new CommandDefinition(
            "usp_CRM_GetShowingAgents",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task AppendRecordLookupAsync(int idShowing, string recordLookupJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AppendRecordLookup",
            new { IdShowing = idShowing, RecordLookupJson = recordLookupJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Instructions ───────────────────────────────────────────────────────

    public async Task<ListingInstruction?> GetInstructionsAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingInstruction>(new CommandDefinition(
            "usp_CRM_GetListingInstructions",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateInstructionsAsync(int idListing, string instructionsJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListingInstructions",
            new { IdListing = idListing, InstructionsJson = instructionsJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Pocket listings ────────────────────────────────────────────────────

    public async Task<PocketListing?> GetPocketListingAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<PocketListing>(new CommandDefinition(
            "usp_CRM_GetPocketListingById",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddPocketListingAsync(string pocketListingJson, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreatePocketListing",
            new { PocketListingJson = pocketListingJson, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdatePocketListingAsync(int idListing, string pocketListingJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdatePocketListing",
            new { IdListing = idListing, PocketListingJson = pocketListingJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeletePocketListingAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeletePocketListing",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Cross-marketing ────────────────────────────────────────────────────

    public async Task<CrossMarketingListing?> GetCrossMarketingAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<CrossMarketingListing>(new CommandDefinition(
            "usp_CRM_GetListingForCrossMarketing",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ToggleCrossMarketingAsync(int idListing, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddRemoveListingForCrossMarketing",
            new { IdListing = idListing, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> CheckCrossMarketingAvailableAsync(int idListing, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_CheckIfCrossMarketingIsAvailableForListing",
            new { IdListing = idListing, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> CheckCrossMarketingSharedAsync(int idListing, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_CheckIfCrossMarketingListingIsShared",
            new { IdListing = idListing, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CrossMarketingListing>> GetCrossMarketingListingsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<CrossMarketingListing>(new CommandDefinition(
            "usp_CRM_GetCrossMarketingListings",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task UpdateCrossMarketingEBlastDateAsync(int idListing, DateOnly eBlastDate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCrossMarketingEBlastDate",
            new { IdListing = idListing, EBlastDate = eBlastDate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Daily quick look ───────────────────────────────────────────────────

    public async Task ToggleDailyQuickLookAsync(int idListing, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddRemoveListingForDailyQuickLook",
            new { IdListing = idListing, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<ListingDailyQuickLookConfig?> GetDailyQuickLookConfigAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingDailyQuickLookConfig>(new CommandDefinition(
            "usp_CRM_GetListingsDailyQuickLookConfig",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<DailyQuickLookByRegion>> GetDailyQuickLookByRegionAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<DailyQuickLookByRegion>(new CommandDefinition(
            "usp_CRM_GetDailyQuickLookListingsByRegion",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Marketing packages ─────────────────────────────────────────────────

    public async Task<int> RequestMarketingPackageAsync(int idListing, string marketingRequestJson, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateListingMarketingRequest",
            new { IdListing = idListing, MarketingRequestJson = marketingRequestJson, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<ListingMarketingRequest?> GetMarketingRequestAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingMarketingRequest>(new CommandDefinition(
            "usp_CRM_GetListingMarketingRequest",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Property websites ──────────────────────────────────────────────────

    public async Task<int> CreatePropertyWebsiteAsync(int idListing, string requestJson, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreatePropertyWebsiteRequest",
            new { IdListing = idListing, RequestJson = requestJson, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<PropertyWebsite?> GetPropertyWebsiteAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<PropertyWebsite>(new CommandDefinition(
            "usp_CRM_GetPropertyWebsite",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<PropertyWebsiteTheme>(new CommandDefinition(
            "usp_CRM_GetPropertyWebsiteThemes",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task ExtendPropertyWebsiteAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ExtendPropertyWebsiteExpirationDate",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<PropertyWebsite?> GetPropertyWebsiteForMainNavAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<PropertyWebsite>(new CommandDefinition(
            "usp_CRM_GetPropertyWebsiteForMainNav",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Coming soon ────────────────────────────────────────────────────────

    public async Task<ComingSoonPropertyWebsite?> GetComingSoonPropertyWebsiteAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ComingSoonPropertyWebsite>(new CommandDefinition(
            "usp_CRM_GetComingSoonPropertyWebsite",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> CreateComingSoonPropertyWebsiteAsync(int idListing, string requestJson, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateComingSoonPropertyWebsiteRequest",
            new { IdListing = idListing, RequestJson = requestJson, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task MatchActiveListingAsync(int idListing, string matchRequestJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_MatchActiveListing",
            new { IdListing = idListing, MatchRequestJson = matchRequestJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeactivateComingSoonAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeactivateComingSoonPropertyWebsite",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Listing>> GetMatchedActiveListingsAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<Listing>(new CommandDefinition(
            "usp_CRM_GetMatchedActiveListings",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    // ── Enter-listing wizard ───────────────────────────────────────────────

    public async Task<EnterListingOptions?> GetEnterListingOptionsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<EnterListingOptions>(new CommandDefinition(
            "usp_CRM_GetEnterListingOptions",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ListingAmenity>> GetAmenitiesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<ListingAmenity>(new CommandDefinition(
            "usp_CRM_GetListingAmenities",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Listing>> GetEnterListingsByStatusAsync(int idWebsite, string? status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<Listing>(new CommandDefinition(
            "usp_CRM_GetEnterListingsByStatus",
            new { IdWebsite = idWebsite, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<Listing?> GetEnterListingByIdAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Listing>(new CommandDefinition(
            "usp_CRM_GetEnterListingById",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> SaveEnterListingAsync(string enterListingJson, int idWebsite, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_SaveEnterListing",
            new { EnterListingJson = enterListingJson, IdWebsite = idWebsite, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> CheckMlsIdExistsAsync(string mlsId, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_CheckMLSIdExists",
            new { MlsId = mlsId, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteInactiveListingAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteInactiveListing",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Draft wizard steps ─────────────────────────────────────────────────

    public async Task<int> StartDraftAsync(string streetAddress, string? mlsNumber, int idWebsite, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateListingDraft",
            new { StreetAddress = streetAddress, MlsNumber = mlsNumber, IdWebsite = idWebsite, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveAddressAsync(int idListing, string addressJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveListingAddress",
            new { IdListing = idListing, AddressJson = addressJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveDetailsAsync(int idListing, string detailsJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveListingDetails",
            new { IdListing = idListing, DetailsJson = detailsJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SavePricingAsync(int idListing, string pricingJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveListingPricing",
            new { IdListing = idListing, PricingJson = pricingJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveMediaAsync(int idListing, string mediaJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveListingMedia",
            new { IdListing = idListing, MediaJson = mediaJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> SubmitListingAsync(int idListing, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_PublishListing",
            new { IdListing = idListing, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<ListingDraftStatus?> GetDraftStatusAsync(int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ListingDraftStatus>(new CommandDefinition(
            "usp_CRM_GetListingDraftStatus",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<AccountSummary?> GetAccountSummaryAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AccountSummary>(new CommandDefinition(
            "usp_CRM_GetAccountSummaryByContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
