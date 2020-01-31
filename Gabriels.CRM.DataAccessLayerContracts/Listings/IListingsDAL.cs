using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDAL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite);

		Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUser);

		Task<int> CreatePocketListingAsync(int idAccountGroup, int idAccount, string idAgent, string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<int> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel, string authenticationToken);

		Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);

		Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing, bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData);

		Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext);

		Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing, DateTime? date);

		Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(int idAppUserContext, IEnumerable<StringValueInfo> idListings);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUser, string region);

		Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>> GetlistingImpressionsReportDataAsync(int idAccountGroup, int idAccount, string idListing, int mode, DateTime? startDate, DateTime? endDate);
		
		Task<IEnumerable<PocketListingInfo>> GetPocketListingsAsync(int idAccount, int idAccountGroup, string idAgent);

		Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing);
		
		Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext);

		Task<ListingESInfo> GetListingByIdMLSAsync(string accountHierarchy, string idMLS, ElasticSearchType elasticSearchType);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
														string accountHierarchy,
														int idClient,
														ListingsQueryType listingsQueryType,
														Dictionary<string, object> filters,
														string[] fields,
														ElasticSearchType elasticSearchType,
														int recordsFrom = 0,
														int size = 500,
														string orderBy = null,
														bool orderAscending = false);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields, ElasticSearchType elasticSearchType);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string idMLS, string zip, string[] fields, ElasticSearchType elasticSearchType);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields, ElasticSearchType elasticSearchType);

		Task<IEnumerable<ListingAgentInfo>> GetAgentContactInfoAsync(string accountHierarchy, string idAgents);

		Task<ListingExtraDataInfo> GetListingExtraInfoAsync(string accountHierarchy, string idListing);

		Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing);
		
		Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy, string idListing);

		Task<IEnumerable<OfficeInfo>> GetClientOfficeAsync(int idWebsite);

		Task<IEnumerable<RegionInfo>> GetCustomNeighborhoodsAsync(int idWebsite);

		Task<IEnumerable<CustomFilterInfo>> GetCustomFiltersAsync(int idAccountGroup, int idAccount);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(string accountHierarchy, int idClient, ListingsQueryType listingsQueryType);
	}
}
