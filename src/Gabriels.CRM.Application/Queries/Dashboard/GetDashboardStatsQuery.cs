using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Dashboard;

public sealed record GetDashboardStatsQuery(int IdContext, int IdWebsite)
    : IRequest<Result<DashboardStats>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => ["dashboard"];
}

public sealed record DashboardStats(
    int TotalContacts,
    int ActiveLeads,
    int TotalListings,
    int NewThisMonth);

public sealed class GetDashboardStatsQueryHandler(
    IContactRepository contactRepository,
    ILeadRepository leadRepository,
    IListingRepository listingRepository)
    : IRequestHandler<GetDashboardStatsQuery, Result<DashboardStats>>
{
    public async Task<Result<DashboardStats>> Handle(GetDashboardStatsQuery query, CancellationToken ct)
    {
        // PageSize=1 is intentional — TotalCount is returned by the SP regardless of page size,
        // so we pay for only 1 row of data transfer while getting the accurate total.
        var contactsTask = contactRepository.SearchAsync(
            new ContactSearchFilter { IdContext = query.IdContext, Page = 1, PageSize = 1 }, ct);

        var activeLeadsTask = leadRepository.SearchAsync(
            new LeadSearchFilter { IdContext = query.IdContext, Status = "Active", Page = 1, PageSize = 1 }, ct);

        var listingsTask = listingRepository.SearchAsync(
            new ListingSearchFilter { IdWebsite = query.IdWebsite, Page = 1, PageSize = 1 }, ct);

        var newThisMonthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var newThisMonthTask = contactRepository.SearchAsync(
            new ContactSearchFilter
            {
                IdContext = query.IdContext,
                CreatedAfter = newThisMonthStart,
                Page = 1,
                PageSize = 1
            }, ct);

        await Task.WhenAll(contactsTask, activeLeadsTask, listingsTask, newThisMonthTask);

        return Result.Success(new DashboardStats(
            TotalContacts: (await contactsTask).TotalCount,
            ActiveLeads: (await activeLeadsTask).TotalCount,
            TotalListings: (await listingsTask).TotalCount,
            NewThisMonth: (await newThisMonthTask).TotalCount));
    }
}
