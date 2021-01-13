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
using System.Linq;
using System;

namespace Gabriels.CRM.DataAccessLayer.Calendar
{
	class CalendarDAL : BaseDataAccessLayer, ICalendarDAL
	{
		public CalendarDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> AddCalendarEventAsync(string title, string description, char isPrivate, DateTime? startDate, DateTime? endDate, char isAllDay, int idEventType, int idLead, string idListing, int idAccount, int idAccountGroup, int idAppUserContext, string idAgent)
		{
			var result = await QueryAsync<CalendarEventInfo>("usp_CRM_CreateCalendarEvent", new
			{
				Title = title,
				Description = description,
				IsPrivate = isPrivate,
				StartDate = startDate,
				EndDate = endDate,
				IsAllDay = isAllDay,
				IdEventType = idEventType,
				IdLead = idLead,
				IdListing = idListing,
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				IdAppUserContext = idAppUserContext,
				IdAgent = idAgent
				
			});
			if (result != null && result.ToList().Any() && result.ToList().First().IdCalendarEvent > 0 )
			{
				return result.ToList().First().IdCalendarEvent;
			}
			return 0;
		}
		public async Task<int> UpdateCalendarEventAsync(int idCalendarEvent, string title, string description, string isPrivate, DateTime? startDate, DateTime? endDate, string isAllDay, int? idEventType, int? idLead, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared)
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
				IdAppUserContext = idAppUserContext,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}
		public async Task<int> UpdateEventStatusAsync(int idCalendarEvent, EventStatus eventStatus, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await ExecuteAsync("usp_CRM_UpdateCalendarEvent", new
			{
				IdCalendarEvent = idCalendarEvent,
				IdEventStatus = (int) eventStatus,
				IdAppUserContext = idAppUserContext,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
						.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}
		public async Task<IEnumerable<CalendarEventInfo>> GetCalendarEventsAsync(int idAppUserContext, int idAccountGroup, int idAccount, string idAgent, string idListing, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await QueryAsync<CalendarEventInfo>("usp_CRM_GetCalendarEvent", new
			{
				IdAppUserContext = idAppUserContext,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount, 
				IdAgent = idAgent, 
				IdListing = idListing,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
						.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)

			});
		}

		public async Task<RecurringEventInfo> GetRecurringEventByIdAsync(int idRecurringEvent, int idAppUserContext, int idAccountGroup, int idAccount, string idAgent)
		{
			return await QueryFirstOrDefaultAsync<RecurringEventInfo>("usp_CRM_GetCalendarRecurringEventById", new
			{
				IdAppUserContext = idAppUserContext,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAgent = idAgent,
				IdRecurringEvent = idRecurringEvent
			});
		}


	}
}
