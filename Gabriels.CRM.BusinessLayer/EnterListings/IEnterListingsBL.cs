using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EnterListings
{
	[Intercept(InterceptorService.Security)]
	public interface IEnterListingsBL
	{
		Task<IEnumerable<ListingType>> GetListingTypesAsync();

		Task<IEnumerable<ListingStatus>> GetListingStatusAsync();

		Task<IEnumerable<ListingPropertyType>> GetPropertyTypesAsync();

		Task<IEnumerable<FinancialTimePeriod>> GetFinancialTimePeriodsAsync();

		Task<IEnumerable<OpenhouseTime>> GetOpenhouseTimesAsync();

		Task<IEnumerable<OpenhouseType>> GetOpenhouseTypesAsync();

		Task<IEnumerable<PhoneType>> GetPhoneTypesAsync();

		Task<IEnumerable<Language>> GetLanguagesAsync();

		Task<Listing> SaveEnterListingAsync(EnterListing enterListing);

		Task<EnterListing> GetEnterListingByIdListingAsync(string idListing);

		Task<IEnumerable<AmenitiesCategory>> GetAmenitiesCategoryAsync();

		Task<IEnumerable<Amenities>> GetAmenitiesAsync(string idListing);

		Task<bool> CheckEnterListingIsAvailableInCRMAsync(string idListing);

		Task<IEnumerable<Representation>> GetRepresentationAsync();

        Task<Tuple<List<EnterListing>, int>> GetEnterListingsByStatusAsync(int from, int to, string searchVal, string searchKey,
			string orderBy, bool orderAscending, string listingStatus);

		Task<bool> DeleteInactiveListingAsync(string idListing);

		Task<IEnumerable<EnterListing>> GetEnterListingsQuickSearchAsync(string searchTerm, string listingStatus);

		Task<bool> CheckMLSIdExistsInDBAsync(string idMLS);

		Task<RecentlyEnteredLocation> GetRecentlyEnteredLocationByUserAsync();

		Task<IEnumerable<Listing>> GetEnterListingsForPWMAsync(string searchTerm);
	}
}
