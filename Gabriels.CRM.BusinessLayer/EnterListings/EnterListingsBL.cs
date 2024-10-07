using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EnterListings
{
    public class EnterListingsBL : BaseBL, IEnterListingsBL
	{
		private readonly IEnterListingsDAL _enterListingsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public EnterListingsBL(IEnterListingsDAL enterListingsDAL, IApplicationUserProvider applicationUserProvider,
			ITimeZoneBL timeZoneBL)
		{
			_enterListingsDAL = enterListingsDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<IEnumerable<ListingType>> GetListingTypesAsync()
		{
			return Mapper.Map<IEnumerable<ListingType>>(await _enterListingsDAL.GetListingTypesAsync());
		}

		public async Task<IEnumerable<ListingStatus>> GetListingStatusAsync()
		{
			return Mapper.Map<IEnumerable<ListingStatus>>(await _enterListingsDAL.GetListingStatusAsync());
		}

		public async Task<IEnumerable<ListingPropertyType>> GetPropertyTypesAsync()
		{
			return Mapper.Map<IEnumerable<ListingPropertyType>>(await _enterListingsDAL.GetPropertyTypesAsync());
		}

		public async Task<IEnumerable<FinancialTimePeriod>> GetFinancialTimePeriodsAsync()
		{
			return Mapper.Map<IEnumerable<FinancialTimePeriod>>(await _enterListingsDAL.GetFinancialTimePeriodsAsync());
		}

		public async Task<IEnumerable<OpenhouseTime>> GetOpenhouseTimesAsync()
		{
			return Mapper.Map<IEnumerable<OpenhouseTime>>(await _enterListingsDAL.GetOpenhouseTimesAsync());
		}

		public async Task<IEnumerable<OpenhouseType>> GetOpenhouseTypesAsync()
		{
			return Mapper.Map<IEnumerable<OpenhouseType>>(await _enterListingsDAL.GetOpenhouseTypesAsync());
		}

		public async Task<IEnumerable<PhoneType>> GetPhoneTypesAsync()
		{
			return Mapper.Map<IEnumerable<PhoneType>>(await _enterListingsDAL.GetPhoneTypesAsync());
		}

		public async Task<IEnumerable<Language>> GetLanguagesAsync()
		{
			return Mapper.Map<IEnumerable<Language>>(await _enterListingsDAL.GetLanguagesAsync());
		}

		public async Task<Listing> SaveEnterListingAsync(EnterListing enterListing)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			enterListing.IdAccount = currentUser.CurrentContext.IdAccount;
			enterListing.IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;
			var enterListingInfo = Mapper.Map<EnterListingInfo>(enterListing);

			return Mapper.Map<Listing>(await _enterListingsDAL.SaveEnterListingAsync(enterListingInfo,
				currentUser.CurrentContext.IdAppUserContext));
		}

		public async Task<EnterListing> GetEnterListingByIdListingAsync(string idListing)
		{
			var applicationUser = _applicationUserProvider.GetApplicationUser();

			var result = await _enterListingsDAL.GetEnterListingByIdListingAsync(idListing);
			var enterListing = Mapper.Map<EnterListing>(result);

			enterListing.SoldDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
				enterListing.SoldDate, applicationUser.UTCOffsetMinutes), "MM-dd-yyyy") ?? string.Empty;
			foreach (var t in enterListing.EnterListingsMultimedia)
			{
				t.UploadedDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
					t.UploadedDate, applicationUser.UTCOffsetMinutes), "yyyy-MM-dd'T'HH:mm:ss") ?? string.Empty;
			}

			return enterListing;
		}

		public async Task<IEnumerable<AmenitiesCategory>> GetAmenitiesCategoryAsync()
		{
			return Mapper.Map<IEnumerable<AmenitiesCategory>>(await _enterListingsDAL.GetAmenitiesCategoryAsync());
		}

		public async Task<IEnumerable<Amenities>> GetAmenitiesAsync(string idListing)
		{
			return Mapper.Map<IEnumerable<Amenities>>(await _enterListingsDAL.GetAmenitiesAsync(idListing));
		}

		public async Task<bool> CheckEnterListingIsAvailableInCRMAsync(string idListing)
		{
			return await _enterListingsDAL.CheckEnterListingIsAvailableInCRMAsync(idListing);
		}

		public async Task<IEnumerable<Representation>> GetRepresentationAsync()
		{
			return Mapper.Map<IEnumerable<Representation>>(await _enterListingsDAL.GetRepresentationAsync());
		}

		public async Task<Tuple<List<EnterListing>, int>> GetEnterListingsByStatusAsync(int from, int to, string searchVal,
			string searchKey, string orderBy, bool orderAscending, string listingStatus)
		{
			var applicationUser = _applicationUserProvider.GetApplicationUser();
			var status = (int)Enum.Parse(typeof(ListingStatuses), listingStatus, true);

			var result = await _enterListingsDAL.GetEnterListingsByStatusAsync(
				applicationUser.CurrentContext.IdAppUserContext, from, to, searchVal, searchKey, orderBy,
				orderAscending, status);

            var listings = JsonConvert.DeserializeObject<List<EnterListing>>(
                                result.Item1 ?? "[]") ?? new List<EnterListing>();

            foreach (var listing in listings)
            {
                listing.DateNewSource = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											listing.DateAdded, applicationUser.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty;
                listing.Price = decimal.Parse(listing.Price).FormatAsPrice(0, currencySymbol: "$ ");
            }

            return new Tuple<List<EnterListing>, int>(listings, result.Item2);
		}

		public async Task<bool> DeleteInactiveListingAsync(string idListing)
		{
			return await _enterListingsDAL.DeleteInactiveListingAsync(idListing) > 0;
		}

		public async Task<IEnumerable<EnterListing>> GetEnterListingsQuickSearchAsync(string searchTerm,
			string listingStatus)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _enterListingsDAL.GetEnterListingsQuickSearchAsync(user.CurrentContext.IdAppUserContext,
				searchTerm, (int)Enum.Parse(typeof(ListingStatuses), listingStatus, true));

			return Mapper.Map<IEnumerable<EnterListing>>(result);
		}

		public async Task<bool> CheckMLSIdExistsInDBAsync(string idMLS)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _enterListingsDAL.CheckMLSIdExistsInDBAsync(user.CurrentContext.IdAppUserContext, idMLS);
		}

		public async Task<RecentlyEnteredLocation> GetRecentlyEnteredLocationByUserAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _enterListingsDAL.GetRecentlyEnteredLocationByUserAsync(
				user.CurrentContext.IdAppUserContext);
			return Mapper.Map<RecentlyEnteredLocation>(result);
		}

		public async Task<IEnumerable<Listing>> GetEnterListingsForPWMAsync(string searchTerm)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _enterListingsDAL.GetEnterListingsForPWMAsync(
				user.CurrentContext.IdAppUserContext, searchTerm);
			return Mapper.Map<IEnumerable<Listing>>(result);
		}
	}
}
