using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
   public class Instructions
    {
        #region Fields and Properties

         
       public string IdListing { get; set; }
            public string IfActive { get; set; }
            public string IfVacant { get; set; }
            public string ShowingInstruct { get; set; }
            public string EntryInstruct { get; set; }
            public string InstructDetails { get; set; }
            public string Note { get; set; }
            
        #endregion

        #region Constructor
        public Instructions()
        {
        }
        public Instructions(DataRow Record)
        {
            IdListing = Convert.ToString(Record["IdListing"]);
            IfActive = Convert.ToChar(Record["ActivelyShown"]) == 'N' ? "No" : "Yes";
            IfVacant = Convert.ToChar(Record["Vacant"]) == 'N' ? "No" : "Yes";
            ShowingInstruct = Convert.ToString(Record["IdShowingInstructionOption"]);
            EntryInstruct = Convert.ToString(Record["IdEntryInstructionOption"]);
            InstructDetails = Convert.ToString(Record["InstructionDetail"]);
            Note = Convert.ToString(Record["SpecialNotes"]);
        }


        #endregion
    }

   public class Showing
    {
       #region Fields and Properties

       public string IdListingAgent { get; set; }
        public int IdShowingType { get; set; }
        public int IdShowing { get; set; }
       public string IdListing { get; set; }
       public string StartDate { get; set; }
	   public string EndDate { get; set; }
	   public double? UnixStartDate { get; set; }
	   public double? UnixEndDate { get; set; }
       public string Buyer { get; set; }
        public int IdShowingStatusOption { get; set; }
        public string Note { get; set; }
        public int IdContactShowingAgent { get; set; }
        public string ShowingAgentName { get; set; }
        public string ShowingAgentEmail { get; set; }
        public string ShowingAgentPhone { get; set; }
        public string ShowingAgentCompany { get; set; }

        public string ListingTitle { get; set; }
       #endregion

        #region Constructor
        public Showing()
        {
        }

       public Showing(DataRow Record)
       {
           IdShowing = Convert.ToInt32(Record["IdShowingEvent"]);
           IdShowingType =  Convert.ToInt32(Record["IdShowingEventType"]);
           IdListingAgent = (Record.Table.Columns.Contains("IdListingAgent")) ? Convert.ToString(Record["IdListingAgent"]) : "";
           IdListing = Convert.ToString(Record["IdListing"]);
		   var timezoneBL = Container.Resolve<ITimeZoneBL>();
		   
		   var startDate = timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes);
		   StartDate = timezoneBL.ConvertDateTimeToString(startDate, "M/d/yyyy h:mm tt");
		   UnixStartDate = timezoneBL.ConvertToUnixFormat(startDate);
		   
		   var endDate = timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes);
		   EndDate = timezoneBL.ConvertDateTimeToString(endDate, "M/d/yyyy h:mm tt");
		   UnixEndDate = timezoneBL.ConvertToUnixFormat(endDate);

           Buyer = Convert.ToString(Record["Buyer"]);
           IdShowingStatusOption = Convert.ToInt32(Record["IdShowingStatusOption"]);
           Note = Convert.ToString(Record["Note"]);
           IdContactShowingAgent = Convert.ToInt32(Record["IdContactShowingAgent"]);
           ShowingAgentName = Convert.ToString(Record["ShowingAgentName"]);

           ShowingAgentEmail = Convert.ToString(Record["ShowingAgentEmail"]);
           ShowingAgentPhone = Convert.ToString(Record["ShowingAgentPhone"]);
           ShowingAgentCompany = Convert.ToString(Record["ShowingAgentCompany"]);
           ListingTitle = Record.Table.Columns.Contains("ListingTitle")? Convert.ToString(Record["ListingTitle"]):"";
        }


        #endregion
    }
}