using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class Campaign
    {
        #region Fields and Properties

        public int Id { get; set; }
        public string CampaignName { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        //will we need contact agent name ? if so, add logic to match the id with the name
        public string IdAgent { get; set; }
        public string AgentName { get; set;  }
        public int Freequency { get; set; } //frequency
        public string SerializedFilters { get; set; }
        public bool Active { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        
        public int EmailSentPending { get; set; }
        public int EmailSentValidated { get; set; }
        //TODO: add more properties for detail page - 


        #endregion
        #region Constructor

        public Campaign(DataRow Record)
        {
            Id = Convert.ToInt32(Record["IdCampaign"]);
            CampaignName = Convert.ToString(Record["CampaignName"]);
            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
            //IdAgent = Convert.ToString(Record["IdAgent"]);

            Freequency = Convert.ToInt32(Record["Frequency"]);
            SerializedFilters = Convert.ToString(Record["SerializedFilters"]);
            Active = (Convert.ToChar(Record["Active"]) == 'Y');
            DateCreated = Convert.ToDateTime(Record["DateCreated"]).ToShortDateString();
            //do we need to know if campain was created by admin or agent?
            //or another agent in case if campaign is disabled
            CreatedBy = Convert.ToString(Record["CreatedBy"]);
            CreatedByName = (CreatedBy.Contains("admin") ? "Admin" : "");
            LeadName = Convert.ToString(Record["LeadName"]);

            EmailSentPending = (Record.Table.Columns.Contains("EmailSentPending"))?Convert.ToInt32(Record["EmailSentPending"]):-1;
            EmailSentValidated = (Record.Table.Columns.Contains("EmailSentValidated")) ? Convert.ToInt32(Record["EmailSentValidated"]) : -1;
        }


        #endregion
    }
}