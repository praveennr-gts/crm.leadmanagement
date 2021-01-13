using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.Common.Enums;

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
		Task<IEnumerable<CalendarEvent>> GetCalendarEventsAsync(string idListing = null);
		Task<RecurringEvent> GetRecurringEventByIdAsync(int idRecurringEvent);

	}
}