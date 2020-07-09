using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.Calendar
{
	[Intercept(InterceptorService.Security)]
	public interface ICalendarDAL
	{
		Task<int> UpdateCalendarEventAsync(int idCalendarEvent,
			string title,
			string description,
			string isPrivate,
			string startDate,
			string endDate,
			string isAllDay,
			string idEventType,
			string idLead,
			string authenticationToken,
			IEnumerable<StringValueInfo> idAgentsShared
		);
		Task<int> UpdateEventStatusAsync(int idCalendarEvent, EventStatus eventStatus, string authenticationToken, IEnumerable<StringValueInfo> idAgentsShared);
		Task<IEnumerable<CalendarEventInfo>> GetCalendarEventsAsync(int idAppUser, int idAccountGroup, int idAccount, string idAgent, string idListing, IEnumerable<StringValueInfo> idAgentsShared);
	}
}