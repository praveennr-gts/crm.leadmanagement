using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;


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
		
		public async Task<int> CreatePocketListingAsync(string listingInfo, string zipCode)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CreatePocketListingAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, listingInfo, zipCode);
		}

		public async Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.UpdatePocketListingAsync(idListing, listingInfo, active, zipCode, user.Token) > 0;
		}

		public async Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			var result = await _listingsDAL.GetListingExpenseCategoriesByIdWebsiteAsync(idWebsite);

			return Mapper.Map<IEnumerable<ListingExpenseCategory>>(result);
		}
	}
}
