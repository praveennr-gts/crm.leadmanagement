using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Calendar
{
    public class CalendarEvent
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
		public string DateCreated { get; set; }
		public string StartDate { get; set; }
        public string EndDate { get; set; }
		public double? UnixDateCreated { get; set; }
		public double? UnixStartDate { get; set; }
		public double? UnixEndDate { get; set; }
		public char IsPrivate { get; set; }       
        public char IsAllDay { get; set; }
        public int IdEventStatus { get; set; }
        public char AllowUpdate { get; set; }
        public int IdRecurringEvent { get; set; }
        public string ListingTitle { get; set; }
        public string IdListing { get; set; }
    }
}


