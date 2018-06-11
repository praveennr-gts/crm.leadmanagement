using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{
    public class Activity {

        public int Type { get; set; }
        public String DisplayType { get; set; }
        public String Description { get; set; }
        public String ContactName { get; set; }
        public string IdAgent { get; set; }
        public string ActivityDoneBy { get; set; }
        public string AgentName { get; set; }
        public string DateCreated { get; set; }
        public string Comments { get; set; }
        public string ValidationStatus { get; set; }
        public int IdCampaignEmail { get; set; }
        public int IdDripEmail { get; set; }

        private BusinessLayer.Entities.Contacts.Contact Contact { get; set; }
       

        public Activity(DataRow Record, bool EnableGTS)
        {
            this.Type = Convert.ToInt32(Record["ActivityType"]);
            if(EnableGTS)
            {
				var contactsBL = Container.Resolve<IContactsBL>();

                this.Contact = (Record["IdContact"] is DBNull)
                               ? null
							   : contactsBL.GetContactByIdContactAsync(Convert.ToInt32(Record["IdContact"])).Result;
            }
            ContactName = (Contact != null && !String.IsNullOrEmpty(Contact.Name)) ? Contact.Name : "";
            DisplayType = "";
            Description = "";
            this.IdAgent = Convert.ToString(Record["IdAgent"]);
             
            this.AgentName = ""; //we will lookup the agent name from the currLoginUserAgents session lookup

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			this.DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));

            this.Comments = Convert.ToString(Record["Comments"]);
            this.ValidationStatus = Convert.ToString(Record["ValidationStatus"]);
            this.IdCampaignEmail = 0;
            this.IdDripEmail = Convert.ToInt32(Record["IdDripEmail"]);
            if ((this.Type == 10 || this.Type == 1020) && this.IdDripEmail > 0 )
            {
               this.IdCampaignEmail =  Convert.ToInt32(Record["IdCampaignEmail"]);
            }
            ActivityDoneBy = (!Record.Table.Columns.Contains("ActivityDoneBy") || Record["ActivityDoneBy"] is DBNull) ? "" : Convert.ToString(Record["ActivityDoneBy"]);
        }
    }

    public class ActivityType
    {
        public bool AllowLogActivity { get; set; }
        public bool EnableStats { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public ActivityType(DataRow Record)
        {
            AllowLogActivity = Convert.ToString(Record["AllowLogActivity"])=="Y" ;
            Description = Convert.ToString(Record["Description"]);
            Type = Convert.ToInt32(Record["ActivityType"]);
            EnableStats = (Record.Table.Columns.Contains("enableStats")) && (Convert.ToString(Record["enableStats"]) == "Y");
        }
    }

    public class ActivitySummary
    {
        public string Name { get; set; }
        public string Activity { get; set; }
        public int Count { get; set; }
        public int LeadCount { get; set; }

        public ActivitySummary(DataRow Record)
        {
            Name = Convert.ToString(Record["AgentNameFirst"]);
            Activity = Convert.ToString(Record["Description"]);
            Count = Convert.ToInt32(Record["ActivityCount"]);
            LeadCount = 0; //initialize later...
        }

    }

    
}