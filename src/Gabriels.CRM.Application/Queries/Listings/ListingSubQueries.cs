using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Listings;

// ── Lookup / search support ────────────────────────────────────────────────

public sealed record GetListingByMlsIdQuery(string MlsId, int IdWebsite) : IRequest<Result<Listing?>>;

internal sealed class GetListingByMlsIdHandler(IListingRepository repo) : IRequestHandler<GetListingByMlsIdQuery, Result<Listing?>>
{
    public async Task<Result<Listing?>> Handle(GetListingByMlsIdQuery req, CancellationToken ct)
        => Result<Listing?>.Success(await repo.GetByMlsNumberAsync(req.MlsId, req.IdWebsite, ct));
}

public sealed record GetListingSearchFiltersQuery(int IdWebsite) : IRequest<Result<ListingSearchFilters?>>;

internal sealed class GetListingSearchFiltersHandler(IListingRepository repo) : IRequestHandler<GetListingSearchFiltersQuery, Result<ListingSearchFilters?>>
{
    public async Task<Result<ListingSearchFilters?>> Handle(GetListingSearchFiltersQuery req, CancellationToken ct)
        => Result<ListingSearchFilters?>.Success(await repo.GetSearchFiltersAsync(req.IdWebsite, ct));
}

public sealed record GetListingMultimediaQuery(int IdListing) : IRequest<Result<IReadOnlyList<TypeMultimedia>>>;

internal sealed class GetListingMultimediaHandler(IListingRepository repo) : IRequestHandler<GetListingMultimediaQuery, Result<IReadOnlyList<TypeMultimedia>>>
{
    public async Task<Result<IReadOnlyList<TypeMultimedia>>> Handle(GetListingMultimediaQuery req, CancellationToken ct)
        => Result<IReadOnlyList<TypeMultimedia>>.Success(await repo.GetMultimediaAsync(req.IdListing, ct));
}

public sealed record GetMarketPulseDataQuery(string? City, string? Zip, string? PropertyType, int IdWebsite) : IRequest<Result<MarketPulseData?>>;

internal sealed class GetMarketPulseDataHandler(IListingRepository repo) : IRequestHandler<GetMarketPulseDataQuery, Result<MarketPulseData?>>
{
    public async Task<Result<MarketPulseData?>> Handle(GetMarketPulseDataQuery req, CancellationToken ct)
        => Result<MarketPulseData?>.Success(await repo.GetMarketPulseDataAsync(req.City, req.Zip, req.PropertyType, req.IdWebsite, ct));
}

public sealed record GetListingImpressionsReportDataQuery(int IdListing) : IRequest<Result<ListingImpressionsReportData?>>;

internal sealed class GetListingImpressionsReportDataHandler(IListingRepository repo) : IRequestHandler<GetListingImpressionsReportDataQuery, Result<ListingImpressionsReportData?>>
{
    public async Task<Result<ListingImpressionsReportData?>> Handle(GetListingImpressionsReportDataQuery req, CancellationToken ct)
        => Result<ListingImpressionsReportData?>.Success(await repo.GetImpressionsReportAsync(req.IdListing, ct));
}

public sealed record GetRegionalCorporateAddressQuery(int IdWebsite) : IRequest<Result<RegionalCorporateAddress?>>;

internal sealed class GetRegionalCorporateAddressHandler(IListingRepository repo) : IRequestHandler<GetRegionalCorporateAddressQuery, Result<RegionalCorporateAddress?>>
{
    public async Task<Result<RegionalCorporateAddress?>> Handle(GetRegionalCorporateAddressQuery req, CancellationToken ct)
        => Result<RegionalCorporateAddress?>.Success(await repo.GetRegionalCorporateAddressAsync(req.IdWebsite, ct));
}

// ── Notes ──────────────────────────────────────────────────────────────────

public sealed record GetListingNotesQuery(int IdListing) : IRequest<Result<IReadOnlyList<ListingNote>>>;

internal sealed class GetListingNotesHandler(IListingRepository repo) : IRequestHandler<GetListingNotesQuery, Result<IReadOnlyList<ListingNote>>>
{
    public async Task<Result<IReadOnlyList<ListingNote>>> Handle(GetListingNotesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingNote>>.Success(await repo.GetNotesAsync(req.IdListing, ct));
}

// ── Expenses ───────────────────────────────────────────────────────────────

public sealed record GetListingExpensesQuery(int IdListing) : IRequest<Result<IReadOnlyList<ListingExpense>>>;

internal sealed class GetListingExpensesHandler(IListingRepository repo) : IRequestHandler<GetListingExpensesQuery, Result<IReadOnlyList<ListingExpense>>>
{
    public async Task<Result<IReadOnlyList<ListingExpense>>> Handle(GetListingExpensesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingExpense>>.Success(await repo.GetExpensesAsync(req.IdListing, ct));
}

public sealed record GetListingExpenseCategoriesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ListingExpenseCategory>>>;

internal sealed class GetListingExpenseCategoriesHandler(IListingRepository repo) : IRequestHandler<GetListingExpenseCategoriesQuery, Result<IReadOnlyList<ListingExpenseCategory>>>
{
    public async Task<Result<IReadOnlyList<ListingExpenseCategory>>> Handle(GetListingExpenseCategoriesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingExpenseCategory>>.Success(await repo.GetExpenseCategoriesAsync(req.IdWebsite, ct));
}

// ── Showings ───────────────────────────────────────────────────────────────

public sealed record GetListingShowingsQuery(int IdListing) : IRequest<Result<IReadOnlyList<ListingShowing>>>;

internal sealed class GetListingShowingsHandler(IListingRepository repo) : IRequestHandler<GetListingShowingsQuery, Result<IReadOnlyList<ListingShowing>>>
{
    public async Task<Result<IReadOnlyList<ListingShowing>>> Handle(GetListingShowingsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingShowing>>.Success(await repo.GetShowingsAsync(req.IdListing, ct));
}

public sealed record GetAllShowingsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ListingShowing>>>;

internal sealed class GetAllShowingsHandler(IListingRepository repo) : IRequestHandler<GetAllShowingsQuery, Result<IReadOnlyList<ListingShowing>>>
{
    public async Task<Result<IReadOnlyList<ListingShowing>>> Handle(GetAllShowingsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingShowing>>.Success(await repo.GetAllShowingsAsync(req.IdWebsite, ct));
}

public sealed record GetShowingAgentsQuery(int IdListing) : IRequest<Result<IReadOnlyList<ShowingAgent>>>;

internal sealed class GetShowingAgentsHandler(IListingRepository repo) : IRequestHandler<GetShowingAgentsQuery, Result<IReadOnlyList<ShowingAgent>>>
{
    public async Task<Result<IReadOnlyList<ShowingAgent>>> Handle(GetShowingAgentsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ShowingAgent>>.Success(await repo.GetShowingAgentsAsync(req.IdListing, ct));
}

// ── Instructions ───────────────────────────────────────────────────────────

public sealed record GetListingInstructionsQuery(int IdListing) : IRequest<Result<ListingInstruction?>>;

internal sealed class GetListingInstructionsHandler(IListingRepository repo) : IRequestHandler<GetListingInstructionsQuery, Result<ListingInstruction?>>
{
    public async Task<Result<ListingInstruction?>> Handle(GetListingInstructionsQuery req, CancellationToken ct)
        => Result<ListingInstruction?>.Success(await repo.GetInstructionsAsync(req.IdListing, ct));
}

// ── Pocket listings ────────────────────────────────────────────────────────

public sealed record GetPocketListingQuery(int IdListing) : IRequest<Result<PocketListing?>>;

internal sealed class GetPocketListingHandler(IListingRepository repo) : IRequestHandler<GetPocketListingQuery, Result<PocketListing?>>
{
    public async Task<Result<PocketListing?>> Handle(GetPocketListingQuery req, CancellationToken ct)
        => Result<PocketListing?>.Success(await repo.GetPocketListingAsync(req.IdListing, ct));
}

// ── Cross-marketing ────────────────────────────────────────────────────────

public sealed record GetListingForCrossMarketingQuery(int IdListing) : IRequest<Result<CrossMarketingListing?>>;

internal sealed class GetListingForCrossMarketingHandler(IListingRepository repo) : IRequestHandler<GetListingForCrossMarketingQuery, Result<CrossMarketingListing?>>
{
    public async Task<Result<CrossMarketingListing?>> Handle(GetListingForCrossMarketingQuery req, CancellationToken ct)
        => Result<CrossMarketingListing?>.Success(await repo.GetCrossMarketingAsync(req.IdListing, ct));
}

public sealed record CheckCrossMarketingAvailableQuery(int IdListing, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class CheckCrossMarketingAvailableHandler(IListingRepository repo) : IRequestHandler<CheckCrossMarketingAvailableQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckCrossMarketingAvailableQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.CheckCrossMarketingAvailableAsync(req.IdListing, req.IdWebsite, ct));
}

public sealed record CheckCrossMarketingSharedQuery(int IdListing, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class CheckCrossMarketingSharedHandler(IListingRepository repo) : IRequestHandler<CheckCrossMarketingSharedQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckCrossMarketingSharedQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.CheckCrossMarketingSharedAsync(req.IdListing, req.IdWebsite, ct));
}

public sealed record GetCrossMarketingListingsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<CrossMarketingListing>>>;

internal sealed class GetCrossMarketingListingsHandler(IListingRepository repo) : IRequestHandler<GetCrossMarketingListingsQuery, Result<IReadOnlyList<CrossMarketingListing>>>
{
    public async Task<Result<IReadOnlyList<CrossMarketingListing>>> Handle(GetCrossMarketingListingsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CrossMarketingListing>>.Success(await repo.GetCrossMarketingListingsAsync(req.IdWebsite, ct));
}

// ── Daily quick look ───────────────────────────────────────────────────────

public sealed record GetDailyQuickLookConfigQuery(int IdWebsite) : IRequest<Result<ListingDailyQuickLookConfig?>>;

internal sealed class GetDailyQuickLookConfigHandler(IListingRepository repo) : IRequestHandler<GetDailyQuickLookConfigQuery, Result<ListingDailyQuickLookConfig?>>
{
    public async Task<Result<ListingDailyQuickLookConfig?>> Handle(GetDailyQuickLookConfigQuery req, CancellationToken ct)
        => Result<ListingDailyQuickLookConfig?>.Success(await repo.GetDailyQuickLookConfigAsync(req.IdWebsite, ct));
}

public sealed record GetDailyQuickLookByRegionQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<DailyQuickLookByRegion>>>;

internal sealed class GetDailyQuickLookByRegionHandler(IListingRepository repo) : IRequestHandler<GetDailyQuickLookByRegionQuery, Result<IReadOnlyList<DailyQuickLookByRegion>>>
{
    public async Task<Result<IReadOnlyList<DailyQuickLookByRegion>>> Handle(GetDailyQuickLookByRegionQuery req, CancellationToken ct)
        => Result<IReadOnlyList<DailyQuickLookByRegion>>.Success(await repo.GetDailyQuickLookByRegionAsync(req.IdWebsite, ct));
}

// ── Marketing packages ─────────────────────────────────────────────────────

public sealed record GetListingMarketingRequestQuery(int IdListing) : IRequest<Result<ListingMarketingRequest?>>;

internal sealed class GetListingMarketingRequestHandler(IListingRepository repo) : IRequestHandler<GetListingMarketingRequestQuery, Result<ListingMarketingRequest?>>
{
    public async Task<Result<ListingMarketingRequest?>> Handle(GetListingMarketingRequestQuery req, CancellationToken ct)
        => Result<ListingMarketingRequest?>.Success(await repo.GetMarketingRequestAsync(req.IdListing, ct));
}

// ── Property websites ──────────────────────────────────────────────────────

public sealed record GetPropertyWebsiteQuery(int IdListing) : IRequest<Result<PropertyWebsite?>>;

internal sealed class GetPropertyWebsiteHandler(IListingRepository repo) : IRequestHandler<GetPropertyWebsiteQuery, Result<PropertyWebsite?>>
{
    public async Task<Result<PropertyWebsite?>> Handle(GetPropertyWebsiteQuery req, CancellationToken ct)
        => Result<PropertyWebsite?>.Success(await repo.GetPropertyWebsiteAsync(req.IdListing, ct));
}

public sealed record GetPropertyWebsiteThemesQuery : IRequest<Result<IReadOnlyList<PropertyWebsiteTheme>>>;

internal sealed class GetPropertyWebsiteThemesHandler(IListingRepository repo) : IRequestHandler<GetPropertyWebsiteThemesQuery, Result<IReadOnlyList<PropertyWebsiteTheme>>>
{
    public async Task<Result<IReadOnlyList<PropertyWebsiteTheme>>> Handle(GetPropertyWebsiteThemesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PropertyWebsiteTheme>>.Success(await repo.GetPropertyWebsiteThemesAsync(ct));
}

public sealed record GetPropertyWebsiteForMainNavQuery(int IdWebsite) : IRequest<Result<PropertyWebsite?>>;

internal sealed class GetPropertyWebsiteForMainNavHandler(IListingRepository repo) : IRequestHandler<GetPropertyWebsiteForMainNavQuery, Result<PropertyWebsite?>>
{
    public async Task<Result<PropertyWebsite?>> Handle(GetPropertyWebsiteForMainNavQuery req, CancellationToken ct)
        => Result<PropertyWebsite?>.Success(await repo.GetPropertyWebsiteForMainNavAsync(req.IdWebsite, ct));
}

// ── Coming soon ────────────────────────────────────────────────────────────

public sealed record GetComingSoonPropertyWebsiteQuery(int IdListing) : IRequest<Result<ComingSoonPropertyWebsite?>>;

internal sealed class GetComingSoonPropertyWebsiteHandler(IListingRepository repo) : IRequestHandler<GetComingSoonPropertyWebsiteQuery, Result<ComingSoonPropertyWebsite?>>
{
    public async Task<Result<ComingSoonPropertyWebsite?>> Handle(GetComingSoonPropertyWebsiteQuery req, CancellationToken ct)
        => Result<ComingSoonPropertyWebsite?>.Success(await repo.GetComingSoonPropertyWebsiteAsync(req.IdListing, ct));
}

public sealed record GetMatchedActiveListingsQuery(int IdListing) : IRequest<Result<IReadOnlyList<Listing>>>;

internal sealed class GetMatchedActiveListingsHandler(IListingRepository repo) : IRequestHandler<GetMatchedActiveListingsQuery, Result<IReadOnlyList<Listing>>>
{
    public async Task<Result<IReadOnlyList<Listing>>> Handle(GetMatchedActiveListingsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Listing>>.Success(await repo.GetMatchedActiveListingsAsync(req.IdListing, ct));
}

// ── Enter-listing wizard ───────────────────────────────────────────────────

public sealed record GetEnterListingOptionsQuery(int IdWebsite) : IRequest<Result<EnterListingOptions?>>;

internal sealed class GetEnterListingOptionsHandler(IListingRepository repo) : IRequestHandler<GetEnterListingOptionsQuery, Result<EnterListingOptions?>>
{
    public async Task<Result<EnterListingOptions?>> Handle(GetEnterListingOptionsQuery req, CancellationToken ct)
        => Result<EnterListingOptions?>.Success(await repo.GetEnterListingOptionsAsync(req.IdWebsite, ct));
}

public sealed record GetListingAmenitiesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ListingAmenity>>>;

internal sealed class GetListingAmenitiesHandler(IListingRepository repo) : IRequestHandler<GetListingAmenitiesQuery, Result<IReadOnlyList<ListingAmenity>>>
{
    public async Task<Result<IReadOnlyList<ListingAmenity>>> Handle(GetListingAmenitiesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingAmenity>>.Success(await repo.GetAmenitiesAsync(req.IdWebsite, ct));
}

public sealed record GetEnterListingsByStatusQuery(int IdWebsite, string? Status) : IRequest<Result<IReadOnlyList<Listing>>>;

internal sealed class GetEnterListingsByStatusHandler(IListingRepository repo) : IRequestHandler<GetEnterListingsByStatusQuery, Result<IReadOnlyList<Listing>>>
{
    public async Task<Result<IReadOnlyList<Listing>>> Handle(GetEnterListingsByStatusQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Listing>>.Success(await repo.GetEnterListingsByStatusAsync(req.IdWebsite, req.Status, ct));
}

public sealed record GetEnterListingByIdQuery(int IdListing) : IRequest<Result<Listing?>>;

internal sealed class GetEnterListingByIdHandler(IListingRepository repo) : IRequestHandler<GetEnterListingByIdQuery, Result<Listing?>>
{
    public async Task<Result<Listing?>> Handle(GetEnterListingByIdQuery req, CancellationToken ct)
        => Result<Listing?>.Success(await repo.GetEnterListingByIdAsync(req.IdListing, ct));
}

public sealed record CheckMlsIdExistsQuery(string MlsId, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class CheckMlsIdExistsHandler(IListingRepository repo) : IRequestHandler<CheckMlsIdExistsQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckMlsIdExistsQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.CheckMlsIdExistsAsync(req.MlsId, req.IdWebsite, ct));
}

// ── Draft wizard ───────────────────────────────────────────────────────────

public sealed record GetListingDraftStatusQuery(int IdListing) : IRequest<Result<ListingDraftStatus?>>;

internal sealed class GetListingDraftStatusHandler(IListingRepository repo) : IRequestHandler<GetListingDraftStatusQuery, Result<ListingDraftStatus?>>
{
    public async Task<Result<ListingDraftStatus?>> Handle(GetListingDraftStatusQuery req, CancellationToken ct)
        => Result<ListingDraftStatus?>.Success(await repo.GetDraftStatusAsync(req.IdListing, ct));
}

// ── Contact account summary ────────────────────────────────────────────────

public sealed record GetContactListingsSummaryQuery(int IdContact) : IRequest<Result<AccountSummary?>>;

internal sealed class GetContactListingsSummaryHandler(IListingRepository repo) : IRequestHandler<GetContactListingsSummaryQuery, Result<AccountSummary?>>
{
    public async Task<Result<AccountSummary?>> Handle(GetContactListingsSummaryQuery req, CancellationToken ct)
        => Result<AccountSummary?>.Success(await repo.GetAccountSummaryAsync(req.IdContact, ct));
}
