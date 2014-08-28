using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class Campaign
    {
        #region Fields and Properties

        /*
         * 
         * 1. Potential Extension: Click Through Tracking code in campaign email, we will add EmailSentClicked.
         */

        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> IdContacts { get; set; } 

        //will we need contact agent name ? if so, add logic to match the id with the name
        public string IdAgent { get; set; }
        public string AgentName { get; set;  }
        public string Active { get; set; }
        public string DateCreated { get; set; }
        public string DateUnsubscribed { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        
        public int EmailSent{ get; set; }
        public int EmailOpened { get; set; }
        public int EmailClicked { get; set; }

        public int EmailSentPending { get; set; }
        public int EmailSentValidated { get; set; }

        public int EmailUnsubscribed { get; set; }
        #endregion
        #region Constructor

        public bool Valid { get; set;  }
        public Campaign()
        {

        }

        public Campaign(DataRow Record)
        {            
            Id = Convert.ToInt32(Record["IdCampaign"]);
            Name = Convert.ToString(Record["CampaignName"]);
            Active = (Record.Table.Columns.Contains("Active"))?Convert.ToString(Record["Active"]):"";
            DateCreated = Convert.ToDateTime(Record["DateCreated"]).ToShortDateString();
            DateUnsubscribed = (Record.Table.Columns.Contains("DateUnsubscribed"))?((Record["DateUnsubscribed"] is DBNull) ? null : Convert.ToDateTime(Record["DateUnsubscribed"]).ToShortDateString()):"";
            //do we need to know if campain was created by admin or agent?
            //or another agent in case if campaign is disabled
            CreatedBy = Convert.ToString(Record["CreatedBy"]);
            CreatedByName = ""; //"(CreatedBy.Contains("admin") ? "Admin" : "");

            EmailSentPending = (Record.Table.Columns.Contains("EmailSentPending")) ? Convert.ToInt32(Record["EmailSentPending"]): 0;
            EmailSentValidated = (Record.Table.Columns.Contains("EmailSentValidated")) ? Convert.ToInt32(Record["EmailSentValidated"]) : 0;

            EmailSent = (Record.Table.Columns.Contains("EmailSent")) ? Convert.ToInt32(Record["EmailSent"]) : 0;
            EmailOpened = (Record.Table.Columns.Contains("EmailOpened")) ? Convert.ToInt32(Record["EmailOpened"]) : 0;
            EmailUnsubscribed = (Record.Table.Columns.Contains("EmailUnsubscribed")) ? Convert.ToInt32(Record["EmailUnsubscribed"]) : 0;

        }


        #endregion
    }

    public class CampaignStats
    {
        public int IdContact { get; set; }
        public int IdLead { get; set; }
        public string Name { get; set; }
        public int ValidationStatus { get; set; }
        public string DisplayValidationStatus { get; set; }
        public CampaignStats(DataRow Record)
        {
            IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
            IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            ValidationStatus = (Record.Table.Columns.Contains("ValidationStatus")) ? Convert.ToInt32(Record["ValidationStatus"]) : -999;
            DisplayValidationStatus = Enum.GetName(typeof (ValidationStatus), ValidationStatus);
        }
    }
}