using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class Activity {

        public ActivityType Type { get; set; }
        public String DisplayType { get; set; }
        public string IdAgent { get; set; }
        public string IdRecord { get; set; }
        public string AgentName { get; set; }
        public string DateCreated { get; set; }
        public string Comments { get; set; }

        public Activity(DataRow Record)
        {

            this.Type = (ActivityType)Convert.ToInt32(Record["ActivityType"]);
            switch (this.Type)
            {
                case ActivityType.Undefined:
                    this.DisplayType = "";
                    break;
                case ActivityType.EmailSent:
                    this.DisplayType = "Email Sent";
                    break;
                case ActivityType.AddNote:
                    this.DisplayType = "Notes Added";
                    break;
                case ActivityType.LeadUpdated:
                    this.DisplayType = "Lead Updated";
                    break;
                case ActivityType.LeadEntered:
                    this.DisplayType = "Lead Entered";
                    break;
                default:
                    this.DisplayType = this.Type.ToString();
                    break;
            }

            this.IdRecord = Convert.ToString(Record["IdRecord"]);
            this.IdAgent = Convert.ToString(Record["IdAgent"]);
            this.AgentName = ""; //we will lookup the agent name from the currLoginUserAgents session lookup
            this.DateCreated = Convert.ToString(Record["DateCreated"]);
            this.Comments = Convert.ToString(Record["Comments"]);
           
        }
    }
}