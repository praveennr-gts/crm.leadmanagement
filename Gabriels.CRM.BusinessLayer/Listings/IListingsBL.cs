using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsBL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummary> GetAccountSummaryAsync(string email, int idContact);

		Task<MarketPulseData> GetMarketPulseDataAsync(string addrZip);

		Task<int> CreatePocketListingAsync(string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, bool? active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);

		Task<int> AddRemoveListingForCrossMarketingAsync(string idListing, bool isSharedGlobally, IEnumerable<IntValue> idAppUsers, string notificationData);

		Task<CrossMarketingListingShareOption> GetListingForCrossMarketingAsync(string idListing);

		Task<Tuple<IEnumerable<ListingES>, int>> GetCrossMarketingListingsAsync();

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(string idListing);

		Task<int> UpdateCrossMarketingEBlastDateAsync(string idListing, DateTime? date);

		Task<IEnumerable<ListingDailyQuickLookConfig>> GetListingsDailyQuickLookConfigAsync(IEnumerable<string> idListings);

		Task<int> AddRemoveListingForDailyQuickLookAsync(string idListing);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(string region);

		Task<ListingImpressionsReportData> GetListingImpressionsReportDataAsync(string idListing, int mode, DateTime? startDate, DateTime? endDate);

		Task<Tuple<List<PocketListing>, int>> GetPocketListingsAsync(int recordsFrom, int recordsTo,
			string showActive, string searchTerm, string orderBy, bool orderAscending);

		Task<PocketListing> GetPocketListingByIdAsync(int idListing, int idAppUserContext = -1);
		
		Task<string> GetRegionalCorporateAddressAsync();

		Task<ListingES> GetListingByIdMLSAsync(string IdMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(Dictionary<string, object> filters,
			ListingFilterType filterType = ListingFilterType.All,
			ElasticSearchType elasticSearchType = ElasticSearchType.Listings, string[] fields = null,
			bool excludeFields = false);

		Task<Tuple<IEnumerable<ListingES>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<Tuple<IEnumerable<ListingES>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string[] channels, string idMLS, string zip, string[] fields = null);

		Task<Tuple<IEnumerable<ListingES>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings);

		Task<IEnumerable<ListingAgent>> GetAgentContactInfoAsync(IEnumerable<string> idAgents);

		Task<ListingExtraData> GetListingExtraInfoAsync(string accountHierarchy, string idListing);

		Task<ListingData> GetListingInfoAsync(string accountHierarchy, string idListing);

		Task<IEnumerable<ListingDataMultimedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing);

		Task<ListingES> GetRandomListingAsync(string accountHierarchy);

		Task<IEnumerable<String>> GetListingIdAgentsSharedAsync(string idListing);

		Task<bool> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimedia> multimedia, string commentsLong);

		Task<bool> UpdateShowingAsync(int idShowing, string startDate, string endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string buyer);

		Task<bool> DeleteShowingAsync(int idShowing);

		Task<bool> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title);

		Task<bool> AddShowingAsync(string idListing, string startDate, string endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string idListingAgent, string buyer);

		Task<IEnumerable<Showing>> GetAllShowingsAsync();

		Task<IEnumerable<Showing>> GetShowingsAsync(string idListing);

		Task<Instructions> GetInstructionsAsync(string idListing);

		Task<bool> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant, int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note);

		Task<bool> DeleteListingExpenseAsync(int idListingExpense);

		Task<ListingExpense> AddListingExpenseAsync(string idListing, string date, string category, double amount, string comments, string attachments);

		Task<IEnumerable<ListingExpense>> GetListingExpensesAsync(string idListing);

		Task<string> GetListingRawDataByIdAsync(string idListing);

		Task<MarketingRequest> GetListingMarketingRequestAsync(string idListing);

		Task<bool> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments);
	}
}