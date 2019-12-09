using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDAL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite);

		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, string accountHierarchy, ListingsQueryType listingsQueryAccountFilterType, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo);

		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetMatchedListingsAsync(int idWebsite, string accountHierarchy, ListingsQueryType listingsQueryAccountFilterType, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo);

		Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUser);

		Task<int> CreatePocketListingAsync(int idAccountGroup, int idAccount, string idAgent, string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<int> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel, string authenticationToken);

		Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);

		Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing, bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData);

		Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext);

		Task<IEnumerable<Dictionary<string, string>>> GetListingsByIdsAsync(int idWebsite, IEnumerable<string> ids);

		Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing, DateTime? date);

		Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing);

		Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(int idAppUserContext, IEnumerable<StringValueInfo> idListings);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUser, string region);

		Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>> GetlistingImpressionsReportDataAsync(int idAccountGroup, int idAccount, string idListing, int mode, DateTime? startDate, DateTime? endDate);

		Task<IEnumerable<PocketListingInfo>> GetPocketListingsAsync(int idAccount, int idAccountGroup, string idAgent);

		Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing);

		Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext);


	}
}
