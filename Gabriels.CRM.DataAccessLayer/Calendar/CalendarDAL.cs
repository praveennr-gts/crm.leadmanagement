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
            if (result != null && result.ToList().Any() && result.ToList().First().IdCalendarEvent > 0)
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
                IdEventStatus = (int)eventStatus,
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

        public async Task<int> CreateCalendarRecurringEventAsync(
            string title,
            string description,
            char isPrivate,
            char isAllDay,
            char isRepeating,
            string repeatType,
            string repeatDays,
            DateTime? startDate,
            DateTime? endDate,
            string startTime,
            string endTime,
            int idEventType,
            int idLead,
            string idListing,
            int idAccount,
            int idAccountGroup,
            int idAppUserContext,
            string idAgent)
        {
            var result = await QueryFirstOrDefaultAsync<RecurringEventInfo>("usp_CRM_CreateCalendarRecurringEvent", new
            {
                IdAppUserContext = idAppUserContext,
                IdAccountGroup = idAccountGroup,
                IdAccount = idAccount,
                IdAgent = idAgent,
                Title = title,
                Description = description,
                IsPrivate = isPrivate,
                IsAllDay = isAllDay,
                IsRepeating = isRepeating,
                RepeatType = repeatType,
                RepeatDays = repeatDays,
                StartDate = startDate,
                EndDate = endDate,
                StartTime = startTime,
                EndTime = endTime,
                IdEventType = idEventType,
                IdLead = idLead,
                IdListing = idListing
            });

            if (result != null && result.IdRecurringEvent > 0)
            {
                return result.IdRecurringEvent;
            }
            return 0;
        }

        public async Task<int> UpdateRecurringEventAsync(
            int idRecurringEvent,
            string title,
            string description,
            char isPrivate,
            char isAllDay,
            char isRepeating,
            string repeatType,
            string repeatDays,
            char forceUpdate,
            DateTime? startDate,
            DateTime? endDate,
            string startTime,
            string endTime,
            int idEventType,
            string idLead,
            int idAccount,
            int idAccountGroup,
            int idAppUserContext,
            string idAgent)
        {
            return await ExecuteAsync("usp_CRM_UpdateCalendarRecurringEvent", new
            {
                IdRecurringEvent = idRecurringEvent,
                IdEventType = idEventType,
                Title = title,
                Description = description,
                IsPrivate = isPrivate,
                IsRepeating = isRepeating,
                RepeatType = repeatType,
                RepeatDays = repeatDays,
                ForceUpdate = forceUpdate,
                StartDate = startDate,
                EndDate = endDate,
                StartTime = startTime,
                EndTime = endTime,
                IsAllDay = isAllDay,
                IdLead = idLead,
                IdAppUserContext = idAppUserContext,
                IdAccountGroup = idAccountGroup,
                IdAccount = idAccount,
                IdAgent = idAgent
            });
        }
        public async Task<int> DeleteRecurringEventAsync(int idRecurringEvent, char forceUpdate, int idAppUserContext)
        {
            return await ExecuteAsync("usp_CRM_DeleteCalendarRecurringEvent", new
            {
                IdRecurringEvent = idRecurringEvent,
                ForceUpdate = forceUpdate,
                IdAppUserContext = idAppUserContext
            });
        }
        public async Task<IEnumerable<RsvpEventInfo>> GetRsvpEventsAsync(int idAppUserContext, int idAccountGroup, int idAccount, string idAgent)
        {
            return await QueryAsync<RsvpEventInfo>("usp_CRM_GetRSVPEvents", new
            {
                IdAppUserContext = idAppUserContext,
                IdAccountGroup = idAccountGroup,
                IdAccount = idAccount,
                IdAgent = idAgent
            });
        }
        public async Task<IEnumerable<string>> GetRsvpEventRecipientsByIdAsync(int idRsvpEvent)
        {
            return await QueryAsync<string>("usp_CRM_GetRSVPEvents", new
            {
                IdRSVPEvent = idRsvpEvent
            });
        }
        public async Task<int> AddRsvpEventAsync(string name, string description, DateTime? startDate, DateTime? endDate, char isAllDay, int participantLimit, int idAccountGroup, int idAccount)
        {
            var result = await QueryFirstOrDefaultAsync<RsvpEventInfo>("usp_CRM_CreateRSVPEvent", new
            {
                IdAccountGroup = idAccountGroup,
                IdAccount = idAccount,
                Name = name,
                Description = description,
                StartDate = startDate,
                EndDate = endDate,
                IsAllDay = isAllDay,
                ParticipantLimit = participantLimit
            });

            if (result != null && result.IdRSVPEvent > 0)
            {
                return result.IdRSVPEvent;
            }
            return -1;
        }
        public async Task<int> DeleteRsvpEventAsync(int idRsvpEvent)
        {
            return await ExecuteAsync("usp_CRM_DeleteRSVPEvent", new
            {
                IdRSVPEvent = idRsvpEvent
            });
        }
        public async Task<int> UpdateRsvpEventAsync(int idRsvpEvent, string name, string description, DateTime? startDate, DateTime? endDate, string isAllDay, int participantLimit, string active)
        {
            return await ExecuteAsync("usp_CRM_UpdateRSVPEvent", new
            {
                IdRsvpEvent = idRsvpEvent,
                Name = name,
                Description = description,
                StartDate = startDate,
                EndDate = endDate,
                IsAllDay = isAllDay,
                ParticipantLimit = participantLimit,
                Active = active
            });
        }
        public async Task<int> AcknowledgeRsvpEventAsync(int idRsvpEvent, int idAppUser, int idAccountGroup, int idAccount, string idAgent)
        {
            return await ExecuteAsync("usp_CRM_AcknowledgeRSVPEvent", new
            {
                IdAccountGroup = idAccountGroup,
                IdAccount = idAccount,
                IdAgent = idAgent,
                IdRSVPEvent = idRsvpEvent,
                IdAppUser = idAppUser
            });
        }
        public async Task<RsvpEventInfo> GetRsvpEventByIdAsync(int idRsvpEvent, int idAppUserContext)
        {
            return await QueryFirstOrDefaultAsync<RsvpEventInfo>("usp_CRM_CreateRSVPEvent", new
            {
                IdRSVPEvent = idRsvpEvent,
                IdAppUserContext = idAppUserContext
            });

        }
    }
}
