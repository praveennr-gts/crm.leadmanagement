using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsBL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummary> GetAccountSummaryAsync(string email, int idContact);

		Task<MarketPulseData> GetMarketPulseDataAsync(string addrZip);

		Task<int> CreatePocketListingAsync(PocketListing pocketListing);

		Task<bool> UpdatePocketListingAsync(PocketListing pocketListing);

		Task<bool> DeletePocketListingAsync(int idPocketListing);

		Task<Tuple<List<PocketListing>, int>> GetPocketListingsAsync(int recordsFrom, int recordsTo,
			string showActive, string searchTerm, string orderBy, bool orderAscending);

		Task<PocketListing> GetPocketListingByIdAsync(int idListing, int idAppUserContext = -1);

		Task<int> AddRemoveListingForCrossMarketingAsync(string idListing, bool isSharedGlobally,
			IEnumerable<IntValue> idAppUsers, string notificationData);

		Task<CrossMarketingListingShareOption> GetListingForCrossMarketingAsync(string idListing);

		Task<Tuple<IEnumerable<ListingES>, int>> GetCrossMarketingListingsAsync();

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(string idListing);

		Task<int> UpdateCrossMarketingEBlastDateAsync(string idListing, DateTime? date);

		Task<IEnumerable<ListingDailyQuickLookConfig>> GetListingsDailyQuickLookConfigAsync(
			IEnumerable<string> idListings);

		Task<int> AddRemoveListingForDailyQuickLookAsync(string idListing);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(string region);

		Task<ListingImpressionsReportData> GetListingImpressionsReportDataAsync(string idListing, int mode,
			DateTime? startDate, DateTime? endDate);

		Task<string> GetRegionalCorporateAddressAsync();

		Task<ListingES> GetListingByIdMLSAsync(string idMLS,
			ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(Dictionary<string, object> filters,
			ListingFilterType filterType = ListingFilterType.All,
			ElasticSearchType elasticSearchType = ElasticSearchType.Listings,
			string[] fields = null, bool excludeFields = false, ListingsQueryContext context = null);

		Task<Tuple<IEnumerable<ListingES>, int>> GetESRecordsByIdsAsync(string accountHierarchy, string[] ids,
			string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<Tuple<IEnumerable<ListingES>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy,
			string[] channels, string idMLS, string zip, string[] fields = null);

		Task<Tuple<IEnumerable<ListingES>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent,
			string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<IEnumerable<ListingAgent>> GetAgentContactInfoAsync(IEnumerable<string> idAgents);

		Task<ListingExtraData> GetListingExtraInfoAsync(string accountHierarchy, string idListing);

		Task<ListingData> GetListingInfoAsync(string accountHierarchy, string idListing);

		Task<IEnumerable<ListingEnhancedMedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing);

		Task<ListingES> GetRandomListingAsync(string accountHierarchy);

		Task<IEnumerable<String>> GetListingIdAgentsSharedAsync(string idListing);

		Task<bool> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimedia> multimedia,
			string commentsLong);

		Task<RecordData> GetRecordsByIdsAsync(string idRecord);

		Task<bool> CheckMLSIdExistsInESAsync(string idMLS,
			ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<IEnumerable<ListingES>> GetExclusiveListingsFeedAsync();

		/// <summary>
		/// Returns the exclusive listings feed for the supplied query context.
		/// Use this overload when calling outside of an authenticated request
		/// (e.g., Windows services, batch jobs, integration tests).
		/// </summary>
		/// <param name="queryContext">The query context describing whose feed to fetch.</param>
		Task<IEnumerable<ListingES>> GetExclusiveListingsFeedAsync(ListingsQueryContext queryContext);


		/// <summary>
		/// The brokerage's top listings for the Media Carousel fallback.
		/// </summary>
		/// <remarks>
		/// Contract the sync relies on: returns AT MOST <paramref name="count"/> listings, all of
		/// them runnable — sales channel, image present — ordered by price descending. The caller
		/// activates everything returned without further filtering.
		/// Scoped to the brokerage (IdWebsite) carried by the context, not to the agent.
		/// </remarks>
		Task<IEnumerable<ListingES>> GetFallbackBrokerListingsFeedAsync(ListingsQueryContext context, int count);
		

		/// <summary>
		/// Every listing belonging to the brokerage, for the Media Carousel's Broker Listings picker.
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
		Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync();

		Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync(ListingsQueryContext context);
	}
}
