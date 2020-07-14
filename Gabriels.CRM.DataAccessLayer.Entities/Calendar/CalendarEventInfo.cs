using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Calendar
{
    public class CalendarEventInfo
    {
        public int IdCalendarEvent { get; set; }
        public int IdLead { get; set; }
		public int IdAppUser { get; set; }
		public string CreatedBy { get; set; }
		public string LeadName { get; set; }
        public int IdContact { get; set; }
        public int IdEventType { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IdAgent { get; set; }
		public string AgentName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
		public DateTime? DateCreated { get; set; }
		public char IsPrivate { get; set; }        
        public char IsAllDay { get; set; }
        public int IdEventStatus { get; set; }
        public char AllowUpdate { get; set; }
        public int IdRecurringEvent { get; set; }        
        public string ListingTitle { get; set; }
        public string IdListing { get; set; }
		
    }
}

