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
            var revent = Mapper.Map<RecurringEvent>(result);

            var dateCreated = _timeZoneBL.ConvertToLocalDateTime(revent.DateCreated, user.UTCOffsetMinutes);
            revent.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated, "M/d/yyyy");

            var startDate = _timeZoneBL.ConvertToLocalDateTime(revent.StartDate, user.UTCOffsetMinutes);
            revent.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm tt");

            var endDate = _timeZoneBL.ConvertToLocalDateTime(revent.EndDate, user.UTCOffsetMinutes);
            revent.StartDate = _timeZoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm tt");

            var startTime = Convert.ToDateTime(revent.StartDate).ToShortDateString() + " " + Convert.ToDateTime(revent.StartTime).ToShortTimeString();
            revent.StartTime = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(startTime, user.UTCOffsetMinutes), "h:mm tt");

            var endTime = Convert.ToDateTime(revent.EndDate).ToShortDateString() + " " + Convert.ToDateTime(revent.EndTime).ToShortTimeString();
            revent.EndTime = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(endTime, user.UTCOffsetMinutes), "h:mm tt");

            return revent;
        }

        public async Task<int> CreateCalendarRecurringEventAsync(
            string title,
            string description,
            char isPrivate,
            char isAllDay,
            char isRepeating,
            string repeatType,
            string repeatDays,
            string startDate,
            string endDate,
            int idEventType = 10,
            int idLead = 0,
            string idListing = null)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
                        user.UTCOffsetMinutes);
            DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
                        user.UTCOffsetMinutes);
            var startTime = start != null
                    ? start.Value.ToShortTimeString()
                    : string.Empty;
            var endTime = end != null
                    ? end.Value.ToShortTimeString()
                    : string.Empty;
            return await _calendarDAL.CreateCalendarRecurringEventAsync(title, description, isPrivate, isAllDay, isRepeating, repeatType, repeatDays, start, end, startTime, endTime, idEventType, idLead, idListing, user.IdAccount, user.IdAccountGroup, user.CurrentContext.IdAppUserContext, user.IdAgent);
        }

        public async Task<bool> UpdateRecurringEventAsync(
            int idRecurringEvent,
            string title,
            string description,
            char isPrivate,
            char isAllDay,
            char isRepeating,
            string repeatType,
            string repeatDays,
            char forceUpdate,
            string startDate,
            string endDate,
            int idEventType = 10,
            string idLead = null)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
                        user.UTCOffsetMinutes);
            DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
                        user.UTCOffsetMinutes);
            var startTime = start != null
                    ? start.Value.ToShortTimeString()
                    : string.Empty;
            var endTime = end != null
                    ? end.Value.ToShortTimeString()
                    : string.Empty;
            var result = await _calendarDAL.UpdateRecurringEventAsync(idRecurringEvent, title, description, isPrivate, isAllDay, isRepeating, repeatType, repeatDays, forceUpdate, start, end, startTime, endTime, idEventType, idLead, user.IdAccount, user.IdAccountGroup, user.CurrentContext.IdAppUserContext, user.IdAgent);

            return result > 0;
        }
        public async Task<bool> DeleteRecurringEventAsync(int idRecurringEvent, char forceUpdate)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _calendarDAL.DeleteRecurringEventAsync(idRecurringEvent, forceUpdate, user.CurrentContext.IdAppUserContext);
            return result > 0;
        }
        public async Task<IEnumerable<RsvpEvent>> GetRsvpEventsAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _calendarDAL.GetRsvpEventsAsync(user.CurrentContext.IdAppUserContext, user.IdAccountGroup, user.IdAccount, user.IdAgent);

            var rsvpEvents = Mapper.Map<IEnumerable<RsvpEvent>>(result);

            if (rsvpEvents == null || !rsvpEvents.Any())
            {
                return new List<RsvpEvent>();
            }

            foreach (RsvpEvent rsvpEvent in rsvpEvents)
            {
                var startDate = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.StartDate, user.UTCOffsetMinutes);
                rsvpEvent.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm:ss tt");

                var endDate = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.EndDate, user.UTCOffsetMinutes);
                rsvpEvent.EndDate = _timeZoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm:ss tt");

                var dateCreated = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.DateCreated, user.UTCOffsetMinutes);
                rsvpEvent.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated, "M/d/yyyy h:mm tt");
            }

            return rsvpEvents;
        }
        public async Task<IEnumerable<string>> GetRsvpEventRecipientsByIdAsync(int idRsvpEvent)
        {
            return await _calendarDAL.GetRsvpEventRecipientsByIdAsync(idRsvpEvent);
        }
        public async Task<int> AddRsvpEventAsync(string name, string description, string startDate, string endDate, char isAllDay, int participantLimit = 0)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
                        user.UTCOffsetMinutes);
            DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
                        user.UTCOffsetMinutes);

            return await _calendarDAL.AddRsvpEventAsync(name, description, start, end, isAllDay, participantLimit, user.IdAccountGroup, user.IdAccount);
        }
        public async Task<bool> DeleteRsvpEventAsync(int idRsvpEvent)
        {
            var result = await _calendarDAL.DeleteRsvpEventAsync(idRsvpEvent);
            return result > 0;
        }
        public async Task<bool> UpdateRsvpEventAsync(int idRsvpEvent, string name, string description, string startDate, string endDate, string isAllDay, int participantLimit, string active = null)
        {
            if (isAllDay == null)
            {
                throw new ArgumentNullException(nameof(isAllDay));
            }
            var user = _applicationUserProvider.GetApplicationUser();
            DateTime? start = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(startDate),
                        user.UTCOffsetMinutes);
            DateTime? end = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(endDate),
                        user.UTCOffsetMinutes);
            var result = await _calendarDAL.UpdateRsvpEventAsync(idRsvpEvent, name, description, start, end, isAllDay, participantLimit, active);

            return result > 0;
        }
        public async Task<bool> AcknowledgeRsvpEventAsync(int idRsvpEvent)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _calendarDAL.AcknowledgeRsvpEventAsync(idRsvpEvent, user.IdAppUser, user.IdAccountGroup, user.IdAccount, user.IdAgent);
            return result > 0;
        }
        public async Task<RsvpEvent> GetRsvpEventByIdAsync(int idRsvpEvent)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _calendarDAL.GetRsvpEventByIdAsync(idRsvpEvent, user.CurrentContext.IdAppUserContext);

            var rsvpEvent = Mapper.Map<RsvpEvent>(result);

            if (rsvpEvent == null)
            {
                return null;
            }
            var startDate = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.StartDate, user.UTCOffsetMinutes);
            rsvpEvent.StartDate = _timeZoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm:ss tt");

            var endDate = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.EndDate, user.UTCOffsetMinutes);
            rsvpEvent.EndDate = _timeZoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm:ss tt");

            var dateCreated = _timeZoneBL.ConvertToLocalDateTime(rsvpEvent.DateCreated, user.UTCOffsetMinutes);
            rsvpEvent.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated, "M/d/yyyy h:mm tt");

            return rsvpEvent;
        }
    }
}

