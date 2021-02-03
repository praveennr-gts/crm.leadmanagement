using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Calendar
{
    public class RecurringEventInfo
    {
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public int IdRecurringEvent { get; set; }
        public int IdEventType { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public char IsPrivate { get; set; }
        public char IsAllDay { get; set; }
        public char IsRepeating { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        public string RepeatDays { get; set; }
        public string RepeatType { get; set; }
        public string DateCreated { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public char? AllowUpdate { get; set; }

    }
}


