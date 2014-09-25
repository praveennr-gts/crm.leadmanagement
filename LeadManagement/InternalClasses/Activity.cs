using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class Activity {

        public int Type { get; set; }
        public String DisplayType { get; set; }
        public String ContactName { get; set; }
        public string IdAgent { get; set; }
        public string IdRecord { get; set; }
        public string AgentName { get; set; }
        public string DateCreated { get; set; }
        public string Comments { get; set; }
        public string ValidationStatus { get; set; }
        private Contact Contact { get; set; }
        

        public Activity(DataRow Record, bool EnableGTS)
        {
            this.Type = Convert.ToInt32(Record["ActivityType"]);
            if(EnableGTS)
            {
                this.Contact = (Record["IdContact"] is DBNull)
                               ? null
                               : ContactController.GetContact(Convert.ToInt32(Record["IdContact"]));
            }
            string name = (Contact != null && !String.IsNullOrEmpty(Contact.Name)) ? Contact.Name : "";
            ContactName = name;

            DisplayType = "";
            
            
            this.IdRecord = Convert.ToString(Record["IdRecord"]);
            this.IdAgent = Convert.ToString(Record["IdAgent"]);
            this.AgentName = ""; //we will lookup the agent name from the currLoginUserAgents session lookup
            this.DateCreated = Convert.ToString(Record["DateCreated"]);
            this.Comments = Convert.ToString(Record["Comments"]);
            this.ValidationStatus = Convert.ToString(Record["ValidationStatus"]);
            

        }
    }
}