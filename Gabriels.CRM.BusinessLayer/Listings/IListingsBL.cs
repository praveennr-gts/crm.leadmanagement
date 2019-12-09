using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsBL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);

		Task<AccountSummary> GetAccountSummaryAsync(string email, int idContact);

		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, string accountHierarchy, ListingsQueryType listingsQueryAccountFilterType, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo);

		Task<MarketPulseData> GetMarketPulseDataAsync(string addrZip);

		Task<int> CreatePocketListingAsync(string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel);

		Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);

		Task<int> AddRemoveListingForCrossMarketingAsync(string idListing, bool isSharedGlobally, IEnumerable<IntValue> idAppUsers, string notificationData);

		Task<CrossMarketingListingShareOption> GetListingForCrossMarketingAsync(string idListing);

		Task<IEnumerable<Dictionary<string, string>>> GetCrossMarketingListingsAsync();

		Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(string idListing);

		Task<bool> CheckIfCrossMarketingListingIsSharedAsync(string idListing);

		Task<int> UpdateCrossMarketingEBlastDateAsync(string idListing, DateTime? date);

		Task<IEnumerable<ListingDailyQuickLookConfig>> GetListingsDailyQuickLookConfigAsync(IEnumerable<string> idListings);

		Task<int> AddRemoveListingForDailyQuickLookAsync(string idListing);

		Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(string region);

		Task<ListingImpressionsReportData> GetlistingImpressionsReportDataAsync(string idListing, int mode, DateTime? startDate, DateTime? endDate);

		Task<IEnumerable<PocketListing>> GetPocketListingsAsync();

		Task<PocketListing> GetPocketListingByIdAsync(int idListing);

		Task<string> GetRegionalCorporateAddressAsync();
	}
}