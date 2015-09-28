using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class CalendarEvent
    {
        #region Fields and Properties

        public int IdCalendarEvent { get; set; }
        public int IdRecurringEvent { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public string DateCreated { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public char IsAllDay { get; set; }
        public char IsPrivate { get; set; }
        public char AllowUpdate { get; set; }
        public int IdEventType { get; set; }
        public int IdContact { get; set; }
        public int IdEventStatus { get; set; }


        #endregion
        #region Constructor


        public CalendarEvent()
        {
        }

        public CalendarEvent(DataRow Record)
        {
            IdCalendarEvent = Convert.ToInt32(Record["IdCalendarEvent"]);
            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            IdEventType = Convert.ToInt32(Record["IdEventType"]);
            Title = Convert.ToString(Record["Title"]);
            Description = Convert.ToString(Record["Description"]);
            IdAgent = (Record["IdAgent"] is DBNull) ? null : Convert.ToString(Record["IdAgent"]);
            StartDate = Convert.ToString(Record["StartDate"]);
            EndDate = Convert.ToString(Record["EndDate"]);
            IsPrivate = Convert.ToChar(Record["IsPrivate"]);
            DateCreated = Convert.ToDateTime(Record["DateCreated"]).ToShortDateString();
            IsAllDay = Convert.ToChar(Record["IsAllDay"]);
            IdEventStatus = Convert.ToInt32(Record["IdEventStatus"]);
            AllowUpdate = Convert.ToChar(Record["AllowUpdate"]);
            IdRecurringEvent = Convert.ToInt32(Record["IdRecurringEvent"]);
        }


        #endregion
    }
}