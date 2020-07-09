using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.BusinessLayer.Calendar
{
	public interface ICalendarBL
	{
		Task<bool> UpdateCalendarEventAsync(int idCalendarEvent,
			string title,
			string description,
			string isPrivate,
			string startDate,
			string endDate,
			string isAllDay,
			string idEventType,
			string idLead,
			string idListing = null);
		Task<bool> DeleteEventAsync(int idCalendarEvent, string idListing = null);
		Task<bool> MarkAsCompletedAsync(int idCalendarEvent, string idListing = null);
		Task<IEnumerable<CalendarEvent>> GetCalendarEventsAsync(string idListing = null);
		
	}
}