using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Calendar;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;

namespace Gabriels.CRM.DataAccessLayer.Calendar
{
	class CalendarDAL : BaseDataAccessLayer, ICalendarDAL
	{
		public CalendarDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> UpdateCalendarEventAsync(int idCalendarEvent, string title, string description, string isPrivate, string startDate, string endDate, string isAllDay, string idEventType, string idLead, string authenticationToken, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await ExecuteAsync("usp_CRM_UpdateCalendarEvent", new
			{
				IdCalendarEvent = idCalendarEvent,
				Title = title,
				Description = description, 
				IsPrivate = isPrivate,
				StartDate = startDate,
				EndDate = endDate,
				IsAllDay = isAllDay,
				IdEventType = idEventType,
				IdLead = idLead,
				AutnenticationToken = authenticationToken,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}
		public async Task<int> UpdateEventStatusAsync(int idCalendarEvent, EventStatus eventStatus, string authenticationToken, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await ExecuteAsync("usp_CRM_UpdateCalendarEvent", new
			{
				IdCalendarEvent = idCalendarEvent,
				EventStatus = (int) eventStatus,
				AuthenticationToken = authenticationToken,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
						.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}
		public async Task<IEnumerable<CalendarEventInfo>> GetCalendarEventsAsync(int idAppUser, int idAccountGroup, int idAccount, string idAgent, string idListing, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await QueryAsync<CalendarEventInfo>("usp_CRM_GetCalendarEvent", new
			{
				IdAppUser = idAppUser,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount, 
				IdAgent = idAgent, 
				IdListing = idListing,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
						.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)

			});
		}


	}
}
