using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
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

		public async Task<bool> DeleteShowingAsync(int idShowing)
		{
			var rowsAffected = await _listingShowingsDAL.DeleteShowingAsync(idShowing);

			return (rowsAffected > 0);
		}
		public async Task<bool> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title)
		{
			var rowsAffected = await _listingShowingsDAL.AppendRecordLookupAsync(idListing, thumbnail, channel, title);

			return (rowsAffected > 0);
		}

		public async Task<bool> AddShowingAsync(string idListing, string startDate, string endDate,
			int idContactShowingAgent, int idShowingStatusOption, string note, string idListingAgent, string buyer)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
				user.UTCOffsetMinutes);
			DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
				user.UTCOffsetMinutes);

			if (idListingAgent != null)
			{
				idListingAgent = idListingAgent.Contains("^") ? idListingAgent.Split('^')[0] : idListingAgent; 
				idListingAgent = idListingAgent.ToLower().Contains("-a-")
					? idListingAgent.Split(new[] {"-a-"}, StringSplitOptions.None)[1]
					: idListingAgent;
			}

			var rowsAffected = await _listingShowingsDAL.AddShowingAsync(idListing, start, end, idContactShowingAgent,
				idShowingStatusOption, note, idListingAgent, buyer);

			return (rowsAffected > 0);
		}

		public async Task<IEnumerable<ListingShowing>> GetAllShowingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingShowingsDAL.GetAllShowingsAsync(user.CurrentContext.IdAccount,
				user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAgent);
			var showings = Mapper.Map<IEnumerable<ListingShowing>>(result).ToList();

			foreach (var showing in showings)
			{
				var startDate = _timeZoneBL.ConvertToLocalDateTime(showing.StartDate, user.UTCOffsetMinutes);
				showing.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm tt");
				showing.UnixStartDate = _timeZoneBL.ConvertToUnixFormat(startDate);

				var endDate = _timeZoneBL.ConvertToLocalDateTime(showing.EndDate, user.UTCOffsetMinutes);
				showing.EndDate = _timeZoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm tt");
				showing.UnixEndDate = _timeZoneBL.ConvertToUnixFormat(endDate);
			}

			return showings;
		}
		
		public async Task<IEnumerable<ListingShowing>> GetShowingsAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingShowingsDAL.GetShowingsAsync(idListing);
			var showings = Mapper.Map<IEnumerable<ListingShowing>>(result);

			foreach (ListingShowing showing in showings)
			{
				var startDate = _timeZoneBL.ConvertToLocalDateTime(showing.StartDate, user.UTCOffsetMinutes);
				showing.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm tt");
				showing.UnixStartDate = _timeZoneBL.ConvertToUnixFormat(startDate);

				var endDate = _timeZoneBL.ConvertToLocalDateTime(showing.EndDate, user.UTCOffsetMinutes);
				showing.EndDate = _timeZoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm tt");
				showing.UnixEndDate = _timeZoneBL.ConvertToUnixFormat(endDate);
			}

			return showings;
		}

	}
}
