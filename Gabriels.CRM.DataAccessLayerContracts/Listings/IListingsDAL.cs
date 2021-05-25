using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	using Gabriels.CRM.Common.Entities.Enums;

	[Intercept(InterceptorService.Security)]
	public interface IListingsDAL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite);

		Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUserContext);

		Task<int> CreatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo);

		Task<int> UpdatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo);

		Task<int> DeletePocketListingAsync(int idAppUserContext, int idPocketListing);

		Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);

		Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing, bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData);

		Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext);

		Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing, DateTime? date);

		Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(int idAppUserContext, IEnumerable<StringValueInfo> idListings);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUserContext, string region);

		Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>>
			GetlistingImpressionsReportDataAsync(int idAppUserContext, int idAccountGroup, int idAccount,
				string idListing, int mode, DateTime? startDate, DateTime? endDate);

		Task<Tuple<IEnumerable<PocketListingInfo>, int>> GetPocketListingsAsync(
		int idAppUserContext, int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending);

		Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing);
		
		Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext);

		Task<ListingESInfo> GetListingByIdMLSAsync(
								string accountHierarchy,
								IEnumerable<int> idClients,
								ListingsQueryType listingsQueryType,
								string idMLS,
								ElasticSearchType elasticSearchType);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
			IEnumerable<string> accountHierarchyList,
			IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType,
			Dictionary<string, object> filters,
			string[] fields,
			ElasticSearchType elasticSearchType,
			int recordsFrom = 0,
			int size = 500,
			string orderBy = null,
			bool orderAscending = false, 
			bool excludeFields = false);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields, ElasticSearchType elasticSearchType);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string[] channels, string idMLS, string zip, string[] fields);

		Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields, ElasticSearchType elasticSearchType);

		Task<IEnumerable<ListingAgentInfo>> GetAgentContactInfoAsync(string idAgents);

		Task<ListingExtraDataInfo> GetListingExtraInfoAsync(string accountHierarchy, string idListing);

		Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing);
		
		Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy, string idListing);

		Task<ListingESInfo> GetRandomListingAsync(string accountHierarchy);
		Task<InstructionsInfo> GetInstructionsAsync(string idListing);
		Task<RawXmlDataInfo> GetListingRawDataByIdAsync(string idListing);
		Task<ListingExpenseInfo> AddListingExpenseAsync(string idListing, DateTime? date, string category,
			double amount, string comments, string attachments);
	}
}
