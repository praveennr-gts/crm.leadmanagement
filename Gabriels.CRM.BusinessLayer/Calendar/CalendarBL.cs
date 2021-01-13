using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Calendar;

namespace Gabriels.CRM.BusinessLayer.Calendar
{
	public class CalendarBL : BaseBL, ICalendarBL
	{
		private readonly ICalendarDAL _calendarDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingsBL _listingsBL;

		public CalendarBL(ICalendarDAL calendarDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IConfigurationBL configurationBL, IListingsBL listingsBL)
		{
			_calendarDAL = calendarDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_configurationBL = configurationBL;
			_listingsBL = listingsBL;

		}

		public async Task<int> AddCalendarEventAsync(string title, string description, char isPrivate, string startDate, string endDate, char isAllDay, int idEventType = 10, int idLead = 0, string idListing = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
						user.UTCOffsetMinutes);
			DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
						user.UTCOffsetMinutes);
			return await _calendarDAL.AddCalendarEventAsync(title, description, isPrivate, start, end, isAllDay, idEventType, idLead, idListing, user.IdAccount, user.IdAccountGroup, user.CurrentContext.IdAppUserContext, user.IdAgent);			
		}

		public async Task<bool> UpdateCalendarEventAsync(int idCalendarEvent, string title, string description, string isPrivate, string startDate, string endDate, string isAllDay, int? idEventType, int? idLead, string idListing = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingCalendarEventsSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();
			}

			DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
						user.UTCOffsetMinutes);
			DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
						user.UTCOffsetMinutes);

			var result = await _calendarDAL.UpdateCalendarEventAsync(idCalendarEvent, title, description, isPrivate, start, end, isAllDay, idEventType, idLead, user.CurrentContext.IdAppUserContext, idAgents);
			return result > 0;

		}
		public async Task<bool> DeleteEventAsync(int idCalendarEvent, string idListing = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingCalendarEventsSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();
			}

			var result = await _calendarDAL.UpdateEventStatusAsync(idCalendarEvent, EventStatus.Deleted, user.CurrentContext.IdAppUserContext, idAgents);
			return result > 0;
		}
		public async Task<bool> MarkAsCompletedAsync(int idCalendarEvent, string idListing = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingCalendarEventsSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();
			}

			var result = await _calendarDAL.UpdateEventStatusAsync(idCalendarEvent, EventStatus.Completed, user.CurrentContext.IdAppUserContext, idAgents);
			
			return result > 0;
		}
		public async Task<IEnumerable<CalendarEvent>> GetCalendarEventsAsync(string idListing = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingCalendarEventsSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();
			}

			var result = await _calendarDAL.GetCalendarEventsAsync(user.CurrentContext.IdAppUserContext, user.IdAccountGroup, user.IdAccount, user.IdAgent, idListing, idAgents);

			var calendarEvents = Mapper.Map<IEnumerable<CalendarEvent>>(result);

			if (calendarEvents == null || !calendarEvents.Any())
			{
				return new List<CalendarEvent>();
			}

			calendarEvents = calendarEvents
				.Where(calEvent => calEvent.IdEventStatus > 0);

			foreach (CalendarEvent calEvent in calendarEvents)
			{

				var startDate = _timeZoneBL.ConvertToLocalDateTime(calEvent.StartDate, user.UTCOffsetMinutes);
				calEvent.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate);
				calEvent.UnixStartDate = _timeZoneBL.ConvertToUnixFormat(startDate);

				var endDate = _timeZoneBL.ConvertToLocalDateTime(calEvent.EndDate, user.UTCOffsetMinutes);
				calEvent.EndDate = _timeZoneBL.ConvertDateTimeToString(endDate);
				calEvent.UnixEndDate = _timeZoneBL.ConvertToUnixFormat(endDate);

				var dateCreated = _timeZoneBL.ConvertToLocalDateTime(calEvent.DateCreated, user.UTCOffsetMinutes);
				calEvent.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated, "M/d/yyyy");
				calEvent.UnixDateCreated = _timeZoneBL.ConvertToUnixFormat(dateCreated);

			}

			return calendarEvents;


		}
		public async Task<RecurringEvent> GetRecurringEventByIdAsync(int idRecurringEvent)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _calendarDAL.GetRecurringEventByIdAsync(idRecurringEvent, user.CurrentContext.IdAppUserContext, user.IdAccountGroup, user.IdAccount, user.IdAgent);
			var revent =   Mapper.Map<RecurringEvent>(result);
			// add logic to add _timezone..

			return revent;
		}



	}
}

