using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;

namespace Gabriels.CRM.BusinessLayer.Calendar
{
	public interface ICalendarBL
	{
		Task<int> AddCalendarEventAsync(string title,
				string description,
				char isPrivate,
				string startDate,
				string endDate,
				char isAllDay,
				int idEventType = 10,
				int idLead = 0,
				string idListing = null);
		Task<bool> UpdateCalendarEventAsync(int idCalendarEvent,
			string title,
			string description,
			string isPrivate,
			string startDate,
			string endDate,
			string isAllDay,
			int? idEventType,
			int? idLead,
			string idListing = null);
		Task<bool> DeleteEventAsync(int idCalendarEvent, string idListing = null);
		Task<bool> MarkAsCompletedAsync(int idCalendarEvent, string idListing = null);
		Task<IEnumerable<CalendarEvent>> GetCalendarEventsAsync(string idListing = null, string selectedDate = null, string orderBy = null, bool orderAscending = false);
		Task<RecurringEvent> GetRecurringEventByIdAsync(int idRecurringEvent);
		Task<int> CreateCalendarRecurringEventAsync(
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
			string idListing = null
		);
		Task<bool> UpdateRecurringEventAsync(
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
			string idLead = null
		);
		Task<bool> DeleteRecurringEventAsync(int idRecurringEvent, char forceUpdate);
		Task<IEnumerable<RsvpEvent>> GetRsvpEventsAsync();
		Task<IEnumerable<string>> GetRsvpEventRecipientsByIdAsync(int idRsvpEvent);
		Task<int> AddRsvpEventAsync(string name, string description, string startDate, string endDate, char isAllDay, int participantLimit = 0);
		Task<bool> DeleteRsvpEventAsync(int idRsvpEvent);
		Task<bool> UpdateRsvpEventAsync(int idRsvpEvent, string name, string description, string startDate, string endDate, string isAllDay, int participantLimit, string active = null);
		Task<bool> AcknowledgeRsvpEventAsync(int idRsvpEvent);
		Task<RsvpEvent> GetRsvpEventByIdAsync(int idRsvpEvent);
	}
}