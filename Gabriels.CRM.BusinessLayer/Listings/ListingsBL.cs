using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.Common.Logging;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsBL : BaseBL, IListingsBL
	{
		private readonly IListingsDAL _listingsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingsBL(IListingsDAL listingsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_listingsDAL = listingsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await _listingsDAL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(idListing, idEmailTemplate);
		}

		public async Task<Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email, int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(email, idContact, user.Website.IdWebsite);
			var listings = Mapper.Map<Entities.Listings.AccountSummary>(listingsInfo);
			if (listings != null)
			{
				listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			}

			return listings;
		}

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await _listingsDAL.GetFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo);
		}

		public async Task<Entities.Listings.MarketPulseData> GetMarketPulseDataAsync(string addrZip)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var marketPulseDataInfo = await _listingsDAL.GetMarketPulseDataAsync(addrZip, user.Website.IdWebsite, user.IdAppUser);

			var marketPulseData = Mapper.Map<Entities.Listings.MarketPulseData>(marketPulseDataInfo);

			return marketPulseData;
		}

		public async Task<int> CreatePocketListingAsync(string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CreatePocketListingAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, listingInfo, zipCode,  address,  addrDisplay,  city,  state,  country,  channel);
		}

		public async Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.UpdatePocketListingAsync(idListing, listingInfo, active, zipCode, address, addrDisplay, city, state, country, channel, user.Token) > 0;
		}

		public async Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			var result = await _listingsDAL.GetListingExpenseCategoriesByIdWebsiteAsync(idWebsite);

			return Mapper.Map<IEnumerable<ListingExpenseCategory>>(result);
		}

		public async Task<int> AddRemoveListingForCrossMarketingAsync(string idListing, bool isSharedGlobally, IEnumerable<IntValue> idAppUsers, string notificationData)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idAppUsersInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idAppUsers);

			var result = await _listingsDAL.AddRemoveListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing, isSharedGlobally, idAppUsersInfo, notificationData);

			return result;
		}

		public async Task<CrossMarketingListingShareOption> GetListingForCrossMarketingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingInfos = await _listingsDAL.GetListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing);

			var crossMarketingListingShareOption = new CrossMarketingListingShareOption
			{
				IsSharedGlobally = listingInfos.Select(l => l.IsSharedGlobally).FirstOrDefault(),
				Users = Mapper.Map<List<CrossMarketingListingShareUser>>(listingInfos.Select(l => l.Users.FirstOrDefault()))
			};

			return crossMarketingListingShareOption;
		}

		public async Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CheckIfCrossMarketingIsAvailableForListingAsync(user.CurrentContext.IdAppUserContext, idListing);
		}

		public async Task<bool> CheckIfCrossMarketingListingIsSharedAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CheckIfCrossMarketingListingIsSharedAsync(user.CurrentContext.IdAppUserContext, idListing);
		}

		public async Task<IEnumerable<Dictionary<string, string>>> GetCrossMarketingListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingIds = Mapper.Map<IEnumerable<CrossMarketingListing>>(await _listingsDAL.GetCrossMarketingListingsAsync(user.CurrentContext.IdAppUserContext)).Select(l => l.IdListing);

			return await _listingsDAL.GetListingsByIdsAsync(user.Website.IdWebsite, listingIds);
		}

		public async Task<int> UpdateCrossMarketingEBlastDateAsync(string idListing, DateTime? date)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.UpdateCrossMarketingEBlastDateAsync(user.CurrentContext.IdAppUserContext, idListing, date);
		}

		public async Task<int> AddRemoveListingForDailyQuickLookAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.AddRemoveListingForDailyQuickLookAsync(user.CurrentContext.IdAppUserContext, idListing);

			return result;
		}

		public async Task<IEnumerable<string>> GetListingsForDailyQuickLookAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.GetListingsForDailyQuickLookAsync(user.CurrentContext.IdAppUserContext);

			return result;
		}

		public async Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(string region)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.GetDailyQuickLookListingsByRegionAsync(user.IdAppUser, region);

			return result;
		}
	}
}
