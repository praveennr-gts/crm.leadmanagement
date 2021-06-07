using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Showings
{
	public class ListingShowingsBL: BaseBL, IListingShowingsBL
	{
		private readonly IListingShowingsDAL _listingShowingsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingShowingsBL(IListingShowingsDAL listingShowingsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_listingShowingsDAL = listingShowingsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> UpdateShowingAsync(int idShowing, string startDate, string endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string buyer)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
				user.UTCOffsetMinutes);
			DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
				user.UTCOffsetMinutes);

			var rowsAffected = await _listingShowingsDAL.UpdateShowingAsync(idShowing, start, end, idContactShowingAgent, idShowingStatusOption, note, buyer);

			return (rowsAffected > 0);
		}

	}
}
