using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.Common.Enums;
using System;

namespace Gabriels.CRM.DataAccessLayerContracts.Calendar
{
	[Intercept(InterceptorService.Security)]
	public interface ICalendarDAL
	{
		Task<int> AddCalendarEventAsync(string title,
				string description,
				char isPrivate,
				DateTime? startDate,
				DateTime? endDate,
				char isAllDay,
				int idEventType,
				int idLead,
				string idListing,
				int idAccount, 
				int idAccountGroup,
				int idAppUserContext,
				string idAgent
			);
		Task<int> UpdateCalendarEventAsync(int idCalendarEvent,
			string title,
			string description,
			string isPrivate,
			DateTime? startDate,
			DateTime? endDate,
			string isAllDay,
			int? idEventType,
			int? idLead,
			int idAppUserContext,
			IEnumerable<StringValueInfo> idAgentsShared
		);
		Task<int> UpdateEventStatusAsync(int idCalendarEvent, EventStatus eventStatus, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared);
		Task<IEnumerable<CalendarEventInfo>> GetCalendarEventsAsync(int idAppUserContext, int idAccountGroup, int idAccount, string idAgent, string idListing, IEnumerable<StringValueInfo> idAgentsShared);
		Task<RecurringEventInfo> GetRecurringEventByIdAsync(int idRecurringEvent, int idAppUserContext, int idAccountGroup, int idAccount, string idAgent);

	}
}