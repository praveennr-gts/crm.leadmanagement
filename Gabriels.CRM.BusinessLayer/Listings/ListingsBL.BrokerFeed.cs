using System;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Listings
{

	/// <summary>
	/// Brokerage-scoped listings feeds, for the Media Carousel's Broker Listings picker and for the
	/// automated fallback.
	/// </summary>
	/// <remarks>
	/// Neither of these is a new query. GetFilteredListingsAsync is already brokerage-wide on the
	/// AgentListings path - the only thing that narrows it to one agent is the "agent" filter, which
	/// is added when the context says IsAgent. Hand it a context whose IsAgent is false and it
	/// returns exactly what a logged-in broker sees:
	///
	///     accountHierarchyList        = ContextAccountHierarchies      (brokerage scope)
	///     showCompanyListingsOnly     = !IsAgent  ->  true             (onlycompanylistings)
	///     listingsQueryAccountFilterType = PrivateListingsQueryAccountFilterType
	///     filters["agent"]            = not set                        (no agent narrowing)
	///
	/// That is deliberate rather than clever: matching the broker's own path means the picker shows
	/// an agent the same set their brokerage sees, and the fallback fills a carousel with listings
	/// the brokerage would itself have published.
	/// </remarks>
	public partial class ListingsBL
	{
		#region Private Const

		/// <summary>Matches the ceiling GetExclusiveListingsFeedAsync already uses.</summary>
		private const int BrokerListingsMaxRecords = 1000;

		/// <summary>
		/// ! VERIFY against the ES mapping. ListingES.Price is a formatted string, so sorting on it
		/// would order 900,000 before 1,000,000. PriceUnformatted and PriceLocal are the numeric
		/// ones. If this field name is wrong, ES falls back to its own ordering and the failure is
		/// silent - the fallback still returns listings, just not the most valuable ones. The
		/// verification query in the notes below tells you which.
		/// </summary>
		private const string FallbackOrderByField = "PriceUnformatted";

		/// <summary>
		/// How far to over-fetch before filtering imageless listings. Three times the target leaves
		/// room for a brokerage where most of the top listings have no photo yet.
		/// </summary>
		private const int FallbackOverFetchFactor = 10;

		#endregion Private Const

		/// <summary>
		/// Every listing belonging to the brokerage. Used by the Broker Listings picker, so it is the complete set - no image filtering, no top-N slice.
		/// </summary>
		/// <remarks>
		/// Contract the carousel relies on:
		///   * scoped to the BROKERAGE (IdWebsite), not to the logged-in agent - an agent calling
		///     this must get the brokerage's listings, not their own;
		///   * the complete set, not a top-N slice. The picker shows everything and lets the agent
		///     choose;
		///   * no image filtering. Listings without a photo belong in the picker, flagged, so the
		///     agent can see them and activate one deliberately if they want to.
		///
		/// GetFallbackBrokerListingsFeedAsync is the narrowed version of this for the automated
		/// fallback: sales channel only, image present, price descending, at most N.
		///
		/// The parameter-less overload resolves the brokerage from the logged-in user, for UI calls.
		/// The context overload is for callers with no authenticated user - the sync service does
		/// not use it today, but the fallback path is the obvious future caller.
		/// </remarks>
		public async Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync() =>
			await GetBrokerListingsFeedAsync(null);

		/// <param name="queryContext">
		/// Null falls back to the logged-in user, for UI calls. Batch callers must supply one.
		/// </param>
		public async Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync(ListingsQueryContext queryContext)
		{
			// A fresh dictionary per call: GetFilteredListingsAsync adds and removes keys as it goes,
			// so a shared instance would carry state between callers.
			var filters = new Dictionary<string, object>
			{
				{ "maxrecords", BrokerListingsMaxRecords }
			};

			var (listings, _) = await GetFilteredListingsAsync(
				filters,
				ListingFilterType.AgentListings,
				queryContext: AsBrokerageContext(queryContext));

			return listings?.ToList() ?? new List<ListingES>();
		}

		/// <summary>
		/// The brokerage's top sales listings for the Media Carousel fallback: sales channel, image
		/// present, price descending, at most <paramref name="count" />.
		/// </summary>
		/// <remarks>
		/// Over-fetches and filters imageless listings here rather than in ES, because the index has
		/// no photo predicate to filter on. A fallback that returned a slide with no image would
		/// publish a blank panel on the agent's website, which is the one outcome the image rule
		/// exists to prevent - so it is better to come back short than to come back broken. The
		/// caller alerts when nothing usable is returned.
		/// </remarks>
		public async Task<IEnumerable<ListingES>> GetFallbackBrokerListingsFeedAsync(
			ListingsQueryContext queryContext, int count)
		{
			if (count <= 0)
			{
				return new List<ListingES>();
			}

			var filters = new Dictionary<string, object>
			{
				{ "channel", MetaTypeValue.Sales },
				{ "orderby", FallbackOrderByField },
				{ "orderascending", false },
				{ "maxrecords", count * FallbackOverFetchFactor }
			};

			var (listings, _) = await GetFilteredListingsAsync(filters, 
				ListingFilterType.AgentListings,
				queryContext: AsBrokerageContext(queryContext));

			return (listings ?? Enumerable.Empty<ListingES>())
				.Where(AgentWebsite.ListingFeedHelper.HasImage)
				.Take(count)
				.ToList();
		}

		/// <summary>
		/// The same context, seen as the brokerage rather than as one of its agents.
		/// </summary>
		/// <remarks>
		/// Only IsAgent changes. It is the single field GetFilteredListingsAsync uses to decide
		/// whether to narrow the query to one agent, so flipping it turns an agent's context into the
		/// brokerage view without touching the account scoping.
		/// A copy, not a mutation: the caller's context is used for their own feed elsewhere in the
		/// same pass, and flipping it in place would silently change that too.
		/// </remarks>
		private ListingsQueryContext AsBrokerageContext(ListingsQueryContext queryContext)
		{
			queryContext = queryContext ?? ListingsQueryContextBuilder.FromApplicationUser(
				_applicationUserProvider.GetApplicationUser());

			return new ListingsQueryContext
			{
				IsAgent = false,
				WebsiteAccountHierarchy = queryContext.WebsiteAccountHierarchy,
				ListingsQueryAccountFilterType = queryContext.ListingsQueryAccountFilterType,
				PrivateListingsQueryAccountFilterType = queryContext.PrivateListingsQueryAccountFilterType,
				ClientIdWebsite = queryContext.ClientIdWebsite,
				CorpWebsiteAccountHierarchy = queryContext.CorpWebsiteAccountHierarchy,
				WebsiteUrl = queryContext.WebsiteUrl,
				IdAppUserContext = queryContext.IdAppUserContext,
				IdAccountGroup = queryContext.IdAccountGroup,
				IdAgent = queryContext.IdAgent,
				ContextAccountHierarchies = queryContext.ContextAccountHierarchies
			};
		}
	}
}
