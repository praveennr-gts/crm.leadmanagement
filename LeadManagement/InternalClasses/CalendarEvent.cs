using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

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
		public double? UnixDateCreated { get; set; }
		public double? UnixStartDate { get; set; }
		public double? UnixEndDate { get; set; }
        public char IsAllDay { get; set; }
        public char IsPrivate { get; set; }
        public char AllowUpdate { get; set; }
        public int IdEventType { get; set; }
        public int IdEventStatus { get; set; }
        public string ListingTitle { get; set;  }
        public string IdListing { get; set; }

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
            IdEventType = Convert.ToInt32(Record["IdEventType"]);
            Title = Convert.ToString(Record["Title"]);
            Description = Convert.ToString(Record["Description"]);
            IdAgent = (Record["IdAgent"] is DBNull) ? null : Convert.ToString(Record["IdAgent"]);

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var startDate = timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			StartDate = timezoneBL.ConvertDateTimeToString(startDate);
	        UnixStartDate = timezoneBL.ConvertToUnixFormat(startDate);

			var endDate = timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			EndDate = timezoneBL.ConvertDateTimeToString(endDate);
	        UnixEndDate = timezoneBL.ConvertToUnixFormat(endDate);

			var dateCreated = timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			DateCreated = timezoneBL.ConvertDateTimeToString(dateCreated, "M/d/yyyy");
			UnixDateCreated = timezoneBL.ConvertToUnixFormat(dateCreated);

            IsPrivate = Convert.ToChar(Record["IsPrivate"]);
            IsAllDay = Convert.ToChar(Record["IsAllDay"]);
            IdEventStatus = Convert.ToInt32(Record["IdEventStatus"]);
            AllowUpdate = Convert.ToChar(Record["AllowUpdate"]);
            IdRecurringEvent = Convert.ToInt32(Record["IdRecurringEvent"]);
            ListingTitle = Convert.ToString(Record["ListingTitle"]);
            IdListing = Convert.ToString(Record["IdListing"]);
        }


        #endregion
    }
    public class RecurringEvent
    {
        #region Fields and Properties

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
        public char AllowUpdate { get; set; }

       
        #endregion
        #region Constructor


        public RecurringEvent()
        {
        }

        public RecurringEvent(DataRow Record)
        {
            IdAgent = (Record["IdAgent"] is DBNull) ? null : Convert.ToString(Record["IdAgent"]);
            IdRecurringEvent = Convert.ToInt32(Record["IdRecurringEvent"]);
            IdEventType = Convert.ToInt32(Record["IdEventType"]);
            Title = Convert.ToString(Record["Title"]);
            Description = Convert.ToString(Record["Description"]);
            
            IsPrivate = Convert.ToChar(Record["IsPrivate"]);
            IsAllDay = Convert.ToChar(Record["IsAllDay"]);
            IsRepeating = Convert.ToChar(Record["IsRepeating"]);
            RepeatDays = Convert.ToString(Record["RepeatDays"]);
            RepeatType = (Record.Table.Columns.Contains("RepeatType")) ? Convert.ToString(Record["RepeatType"]) : null;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
			EndDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");

			var startTime = Convert.ToDateTime(Record["StartDate"]).ToShortDateString() + " " + Convert.ToDateTime(Record["StartTime"]).ToShortTimeString();
			StartTime = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(startTime, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "h:mm tt");

			var endTime = Convert.ToDateTime(Record["EndDate"]).ToShortDateString() + " " + Convert.ToDateTime(Record["EndTime"]).ToShortTimeString();
			EndTime = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(endTime, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "h:mm tt");

            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);

            AllowUpdate = (Record.Table.Columns.Contains("AllowUpdate")) ? Convert.ToChar(Record["AllowUpdate"]) : 'Y';
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            
        }


        #endregion
    }

    public class RsvpEvent
    {
        #region Fields and Properties

        public int IdRSVPEvent { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DateCreated { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public char IsAllDay { get; set; }
        public int ParticipantLimit { get; set; }
        public string IsConfirmed { get; set; }
        public int ConfirmedParticipantCount { get; set; }

        #endregion
        #region Constructor


        public RsvpEvent()
        {
        }

        public RsvpEvent(DataRow Record)
        {
            IdRSVPEvent = Convert.ToInt32(Record["IdRSVPEvent"]);
            Name = Convert.ToString(Record["Name"]);
            Description = Convert.ToString(Record["Description"]);

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt");
			EndDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt");
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");

            IsAllDay = Convert.ToChar(Record["IsAllDay"]);
            ParticipantLimit = Convert.ToInt32(Record["ParticipantLimit"]);
            IsConfirmed = (Record.Table.Columns.Contains("IsConfirmed")) ? Convert.ToString(Record["IsConfirmed"]) : null;
            ConfirmedParticipantCount = (Record.Table.Columns.Contains("ConfirmedParticipantCount")) ? Convert.ToInt32(Record["ConfirmedParticipantCount"]):-1;


        }


        #endregion
    }

    public class AODAssistantAvailability
    {
        #region fields and properties
        public int IdAvailability { get; set; }
        public int IdAppUser { get; set; }
        public string Title { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Name { get; set; }
        public int IdAvailabilityType{get ;set;}
        #endregion
        #region Constructors
        public AODAssistantAvailability() { }

        public AODAssistantAvailability(DataRow Record)
        {
            IdAppUser = (!Record.Table.Columns.Contains("IdAppUser") || Record["IdAppUser"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAppUser"]);
            IdAvailability = (!Record.Table.Columns.Contains("IdAvailability") || Record["IdAvailability"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAvailability"]);
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
			EndDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
			StartDate = Convert.ToString(Record["StartDate"]);
			EndDate = Convert.ToString(Record["EndDate"]);

            Name = (!Record.Table.Columns.Contains("Name") || Record["Name"] is DBNull) ? "" : Convert.ToString(Record["Name"]);
            IdAvailabilityType = (!Record.Table.Columns.Contains("AvailabilityType") || Record["AvailabilityType"] is DBNull) ? 1 : Convert.ToInt32(Record["AvailabilityType"]);
        }
        #endregion
    }
}