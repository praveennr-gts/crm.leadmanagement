using System;
using System.Data;
using Gabriels.CRM.LeadCore;

namespace Gabriels.CRM.LeadManagement
{
    public class LatestLeadMessage
    {
        public string Name { get; set; }
        public int IdLead { get; set; }
        public string Message { get; set; }
        public string DateCreated { get; set; }
       
        public LatestLeadMessage(DataRow Record)
        {
            Name = Convert.ToString(Record["Name"]);
            IdLead = Convert.ToInt32(Record["IdLead"]);
            Message = Convert.ToString(Record["Message"]);
            DateCreated = (!String.IsNullOrEmpty(Record["DateCreated"].ToString())) ? String.Format("{0} {1}", Convert.ToDateTime(Record["DateCreated"]).ToShortDateString(), Convert.ToDateTime(Record["DateCreated"]).ToShortTimeString()) : "";
            Message = Convert.ToString(Record["Message"]);
        }


    }

}