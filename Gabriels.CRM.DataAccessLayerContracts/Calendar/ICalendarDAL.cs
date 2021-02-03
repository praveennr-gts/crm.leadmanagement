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
        Task<int> CreateCalendarRecurringEventAsync(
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
            string idAgent
        );
        Task<int> UpdateRecurringEventAsync(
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
            string idAgent
        );
        Task<int> DeleteRecurringEventAsync(int idRecurringEvent, char forceUpdate, int idAppUserContext);
        Task<IEnumerable<RsvpEventInfo>> GetRsvpEventsAsync(int idAppUserContext, int idAccountGroup, int idAccount, string idAgent);
        Task<IEnumerable<string>> GetRsvpEventRecipientsByIdAsync(int idRsvpEvent);
        Task<int> AddRsvpEventAsync(string name, string description, DateTime? startDate, DateTime? endDate, char isAllDay, int participantLimit, int idAccountGroup, int idAccount);
        Task<int> DeleteRsvpEventAsync(int idRsvpEvent);
        Task<int> UpdateRsvpEventAsync(int idRsvpEvent, string name, string description, DateTime? startDate, DateTime? endDate, string isAllDay, int participantLimit, string active);
        Task<int> AcknowledgeRsvpEventAsync(int idRsvpEvent, int idAppUser, int idAccountGroup, int idAccount, string idAgent);
        Task<RsvpEventInfo> GetRsvpEventByIdAsync(int idRsvpEvent, int idAppUserContext);
    }
}