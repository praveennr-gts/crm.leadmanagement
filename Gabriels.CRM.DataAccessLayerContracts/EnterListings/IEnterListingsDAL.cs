using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.EnterListings
{
	[Intercept(InterceptorService.Security)]
	public interface IEnterListingsDAL
	{
		Task<IEnumerable<ListingTypeInfo>> GetListingTypesAsync();
		Task<IEnumerable<ListingStatusInfo>> GetListingStatusAsync();
		Task<IEnumerable<ListingPropertyTypeInfo>> GetPropertyTypesAsync();
		Task<IEnumerable<FinancialTimePeriodInfo>> GetFinancialTimePeriodsAsync();
		Task<IEnumerable<OpenhouseTimeInfo>> GetOpenhouseTimesAsync();
		Task<IEnumerable<OpenhouseTypeInfo>> GetOpenhouseTypesAsync();
		Task<IEnumerable<PhoneTypeInfo>> GetPhoneTypesAsync();
		Task<IEnumerable<LanguageInfo>> GetLanguagesAsync();
		Task<ListingInfo> SaveEnterListingAsync(EnterListingInfo enterListingInfo, int idAppuserContext);
		Task<EnterListingInfo> GetEnterListingByIdListingAsync(string idListing);
		Task<IEnumerable<AmenitiesCategoryInfo>> GetAmenitiesCategoryAsync();
		Task<IEnumerable<AmenitiesInfo>> GetAmenitiesAsync(string idListing);
		Task<bool> CheckEnterListingIsAvailableInCRMAsync(string idListing);
		Task<IEnumerable<RepresentationInfo>> GetRepresentationAsync();
		Task<Tuple<string, int>> GetEnterListingsByStatusAsync(int idAppUserContext, int from, int to, string searchVal, string searchKey, string orderBy, bool orderAscending, int listingStatus);
		Task<int> DeleteInactiveListingAsync(string idListing);
		Task<IEnumerable<EnterListingQuickSearchInfo>> GetEnterListingsQuickSearchAsync(int idAppUserContext, string searchTerm, int listingStatus);
		Task<bool> CheckMLSIdExistsInDBAsync(int idAppUserContext, string idMLS);
		Task<RecentlyEnteredLocationInfo> GetRecentlyEnteredLocationByUserAsync(int idAppUserContext);
		Task<IEnumerable<ListingInfo>> GetEnterListingsForPWMAsync(int idAppUserContext, string searchTerm);
	}
}
