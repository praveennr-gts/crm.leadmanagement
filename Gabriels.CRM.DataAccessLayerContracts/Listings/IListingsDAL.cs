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

		Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUserContext);

		Task<int> CreatePocketListingAsync(int idAccountGroup, int idAccount, string idAgent, string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<int> UpdatePocketListingAsync(int idListing, string listingInfo, bool? active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel, int idAppUserContext);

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

		Task<Tuple<IEnumerable<PocketListingInfo>, IEnumerable<int>>> GetPocketListingsAsync(int idAccount,
			int idAccountGroup, string idAgent, int recordsFrom, int recordsTo, string showActive, string searchTerm,
			string orderBy, bool orderAscending);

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

		Task<int> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimediaInfo> multimedia, string commentsLong, string idAccount, int idAccountGroup);

		Task<int> UpdateShowingAsync(int idShowing, DateTime? StartDate, DateTime? EndDate, int IdContactShowingAgent, int IdShowingStatusOption, string Note, string Buyer);

		Task<int> DeleteShowingAsync(int idShowing);

		Task<int> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title);

		Task<int> AddShowingAsync(string idListing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string idListingAgent, string buyer);

		Task<IEnumerable<ShowingInfo>> GetAllShowingsAsync(int idAccount, int idAccountGroup, string idAgent);

		Task<IEnumerable<ShowingInfo>> GetShowingsAsync(string idListing);

		Task<InstructionsInfo> GetInstructionsAsync(string idListing);

		Task<int> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant, int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note);

		Task<int> DeleteListingExpenseAsync(int idListingExpense);

		Task<ListingExpenseInfo> AddListingExpenseAsync(string idListing, DateTime? date, string category, double amount, string comments, string attachments);

		Task<IEnumerable<ListingExpenseInfo>> GetListingExpensesAsync(string idListing);

		Task<ListingRawDataInfo> GetListingRawDataByIdAsync(string idListing);

		Task<MarketingRequestInfo> GetListingMarketingRequestAsync(string idListing);

		Task<int> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments, int idAppUser);
	}
}
