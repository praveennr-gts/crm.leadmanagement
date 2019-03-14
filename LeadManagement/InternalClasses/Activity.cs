using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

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
      

        public Activity(DataRow record)
		{
            Type = Convert.ToInt32(record["ActivityType"]);
            ContactName = record.Table.Columns.Contains("ContactName") ? Convert.ToString(record["ContactName"]) : null;
            DisplayType = "";
            Description = "";
            IdAgent = Convert.ToString(record["IdAgent"]);

			// we will lookup the agent name from the currLoginUserAgents session lookup
			AgentName = "";

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));

            Comments = Convert.ToString(record["Comments"]);
            ValidationStatus = Convert.ToString(record["ValidationStatus"]);
            IdCampaignEmail = 0;
            IdDripEmail = Convert.ToInt32(record["IdDripEmail"]);
            
			if ((Type == 10 || Type == 1020) && IdDripEmail > 0 )
            {
               IdCampaignEmail =  Convert.ToInt32(record["IdCampaignEmail"]);
            }

            ActivityDoneBy = !record.Table.Columns.Contains("ActivityDoneBy") || record["ActivityDoneBy"] is DBNull ? "" : Convert.ToString(record["ActivityDoneBy"]);
        }
    }

    public class ActivityType
    {
        public bool AllowLogActivity { get; set; }

        public bool EnableStats { get; set; }

        public string Description { get; set; }

        public int Type { get; set; }

		public int IdCategory { get; set; }

		public string CategoryName { get; set; }
		
		public ActivityType(DataRow record)
        {
            AllowLogActivity = Convert.ToString(record["AllowLogActivity"])=="Y" ;
            Description = Convert.ToString(record["Description"]);
            Type = Convert.ToInt32(record["ActivityType"]);
            EnableStats = record.Table.Columns.Contains("enableStats") && (Convert.ToString(record["enableStats"]) == "Y");
			IdCategory = record.Table.Columns.Contains("IdCategory") && !(record["IdCategory"] is DBNull) ? Convert.ToInt32(record["IdCategory"]) : 0;
			CategoryName = record.Table.Columns.Contains("CategoryName") && !(record["CategoryName"] is DBNull) ? Convert.ToString(record["CategoryName"]) : null;
		}
	}

    public class ActivitySummary
    {
        public string Name { get; set; }
        public string Activity { get; set; }
        public int Count { get; set; }
        public int LeadCount { get; set; }

        public ActivitySummary(DataRow record)
        {
            Name = Convert.ToString(record["AgentNameFirst"]);
            Activity = Convert.ToString(record["Description"]);
            Count = Convert.ToInt32(record["ActivityCount"]);
            LeadCount = 0; //initialize later...
        }
    }
}