using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IListingRepository
{
    // ── Core CRUD ──────────────────────────────────────────────────────────
    Task<Listing?> GetByIdAsync(int idListing, CancellationToken ct = default);
    Task<Listing?> GetByMlsNumberAsync(string mlsNumber, int idWebsite, CancellationToken ct = default);
    Task<PagedResult<Listing>> SearchAsync(ListingSearchFilter filter, CancellationToken ct = default);
    Task<int> CreateAsync(Listing listing, CancellationToken ct = default);
    Task UpdateAsync(Listing listing, CancellationToken ct = default);
    Task DeleteAsync(int idListing, CancellationToken ct = default);

    // ── Lookup / search support ────────────────────────────────────────────
    Task<ListingSearchFilters?> GetSearchFiltersAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<TypeMultimedia>> GetMultimediaAsync(int idListing, CancellationToken ct = default);
    Task<MarketPulseData?> GetMarketPulseDataAsync(string? city, string? zip, string? propertyType, int idWebsite, CancellationToken ct = default);
    Task<ListingImpressionsReportData?> GetImpressionsReportAsync(int idListing, CancellationToken ct = default);
    Task<RegionalCorporateAddress?> GetRegionalCorporateAddressAsync(int idWebsite, CancellationToken ct = default);
    Task EnhanceListingAsync(int idListing, int idWebsite, CancellationToken ct = default);

    // ── Notes ──────────────────────────────────────────────────────────────
    Task<IReadOnlyList<ListingNote>> GetNotesAsync(int idListing, CancellationToken ct = default);
    Task<int> AddNoteAsync(int idListing, string note, int idAppUser, CancellationToken ct = default);
    Task UpdateNoteAsync(int idNote, string note, CancellationToken ct = default);
    Task DeleteNoteAsync(int idNote, CancellationToken ct = default);

    // ── Expenses ───────────────────────────────────────────────────────────
    Task<IReadOnlyList<ListingExpense>> GetExpensesAsync(int idListing, CancellationToken ct = default);
    Task<int> AddExpenseAsync(int idListing, int idCategory, string description, decimal amount, DateOnly date, CancellationToken ct = default);
    Task DeleteExpenseAsync(int idExpense, CancellationToken ct = default);
    Task<IReadOnlyList<ListingExpenseCategory>> GetExpenseCategoriesAsync(int idWebsite, CancellationToken ct = default);

    // ── Showings ───────────────────────────────────────────────────────────
    Task<IReadOnlyList<ListingShowing>> GetShowingsAsync(int idListing, CancellationToken ct = default);
    Task<IReadOnlyList<ListingShowing>> GetAllShowingsAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddShowingAsync(int idListing, int? idContact, string? contactName, string? contactEmail, string? contactPhone, DateTimeOffset showingTime, string? notes, int idAppUser, CancellationToken ct = default);
    Task UpdateShowingAsync(int idShowing, int? idContact, string? contactName, string? contactEmail, string? contactPhone, DateTimeOffset showingTime, string? notes, CancellationToken ct = default);
    Task DeleteShowingAsync(int idShowing, CancellationToken ct = default);
    Task<IReadOnlyList<ShowingAgent>> GetShowingAgentsAsync(int idListing, CancellationToken ct = default);
    Task AppendRecordLookupAsync(int idShowing, string recordLookupJson, CancellationToken ct = default);

    // ── Instructions ───────────────────────────────────────────────────────
    Task<ListingInstruction?> GetInstructionsAsync(int idListing, CancellationToken ct = default);
    Task UpdateInstructionsAsync(int idListing, string instructionsJson, CancellationToken ct = default);

    // ── Pocket listings ────────────────────────────────────────────────────
    Task<PocketListing?> GetPocketListingAsync(int idListing, CancellationToken ct = default);
    Task<int> AddPocketListingAsync(string pocketListingJson, int idWebsite, CancellationToken ct = default);
    Task UpdatePocketListingAsync(int idListing, string pocketListingJson, CancellationToken ct = default);
    Task DeletePocketListingAsync(int idListing, CancellationToken ct = default);

    // ── Cross-marketing ────────────────────────────────────────────────────
    Task<CrossMarketingListing?> GetCrossMarketingAsync(int idListing, CancellationToken ct = default);
    Task ToggleCrossMarketingAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<bool> CheckCrossMarketingAvailableAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<bool> CheckCrossMarketingSharedAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CrossMarketingListing>> GetCrossMarketingListingsAsync(int idWebsite, CancellationToken ct = default);
    Task UpdateCrossMarketingEBlastDateAsync(int idListing, DateOnly eBlastDate, CancellationToken ct = default);

    // ── Daily quick look ───────────────────────────────────────────────────
    Task ToggleDailyQuickLookAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<ListingDailyQuickLookConfig?> GetDailyQuickLookConfigAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<DailyQuickLookByRegion>> GetDailyQuickLookByRegionAsync(int idWebsite, CancellationToken ct = default);

    // ── Marketing packages ─────────────────────────────────────────────────
    Task<int> RequestMarketingPackageAsync(int idListing, string marketingRequestJson, int idAppUser, CancellationToken ct = default);
    Task<ListingMarketingRequest?> GetMarketingRequestAsync(int idListing, CancellationToken ct = default);

    // ── Property websites ──────────────────────────────────────────────────
    Task<int> CreatePropertyWebsiteAsync(int idListing, string requestJson, int idWebsite, CancellationToken ct = default);
    Task<PropertyWebsite?> GetPropertyWebsiteAsync(int idListing, CancellationToken ct = default);
    Task<IReadOnlyList<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync(CancellationToken ct = default);
    Task ExtendPropertyWebsiteAsync(int idListing, CancellationToken ct = default);
    Task<PropertyWebsite?> GetPropertyWebsiteForMainNavAsync(int idWebsite, CancellationToken ct = default);

    // ── Coming soon ────────────────────────────────────────────────────────
    Task<ComingSoonPropertyWebsite?> GetComingSoonPropertyWebsiteAsync(int idListing, CancellationToken ct = default);
    Task<int> CreateComingSoonPropertyWebsiteAsync(int idListing, string requestJson, int idWebsite, CancellationToken ct = default);
    Task MatchActiveListingAsync(int idListing, string matchRequestJson, CancellationToken ct = default);
    Task DeactivateComingSoonAsync(int idListing, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetMatchedActiveListingsAsync(int idListing, CancellationToken ct = default);

    // ── Enter-listing wizard ───────────────────────────────────────────────
    Task<EnterListingOptions?> GetEnterListingOptionsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ListingAmenity>> GetAmenitiesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetEnterListingsByStatusAsync(int idWebsite, string? status, CancellationToken ct = default);
    Task<Listing?> GetEnterListingByIdAsync(int idListing, CancellationToken ct = default);
    Task<int> SaveEnterListingAsync(string enterListingJson, int idWebsite, int idAppUser, CancellationToken ct = default);
    Task<bool> CheckMlsIdExistsAsync(string mlsId, int idWebsite, CancellationToken ct = default);
    Task DeleteInactiveListingAsync(int idListing, CancellationToken ct = default);

    // ── Contact account summary ────────────────────────────────────────────
    Task<AccountSummary?> GetAccountSummaryAsync(int idContact, CancellationToken ct = default);

    // ── Draft wizard steps ─────────────────────────────────────────────────
    Task<int> StartDraftAsync(string streetAddress, string? mlsNumber, int idWebsite, int idAppUser, CancellationToken ct = default);
    Task SaveAddressAsync(int idListing, string addressJson, CancellationToken ct = default);
    Task SaveDetailsAsync(int idListing, string detailsJson, CancellationToken ct = default);
    Task SavePricingAsync(int idListing, string pricingJson, CancellationToken ct = default);
    Task SaveMediaAsync(int idListing, string mediaJson, CancellationToken ct = default);
    Task<int> SubmitListingAsync(int idListing, int idAppUser, CancellationToken ct = default);
    Task<ListingDraftStatus?> GetDraftStatusAsync(int idListing, CancellationToken ct = default);
}

public sealed class ListingSearchFilter
{
    public int IdWebsite { get; init; }
    public string? Query { get; init; }
    public string? Status { get; init; }
    public string? Channel { get; init; }
    public string? PropertyType { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? IdAgent { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}
