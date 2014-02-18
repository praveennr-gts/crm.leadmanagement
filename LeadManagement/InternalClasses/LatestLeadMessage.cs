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
        public RecordType RecordType { get; set; }
        public string Title { get; set; }
        public string IdRecord { get; set; }
        public string SEOUrl { get; set; }
        public string DateCreated { get; set; }
       
        public LatestLeadMessage(DataRow Record, Website Website)
        {
            Name = Convert.ToString(Record["Name"]);
            IdLead = Convert.ToInt32(Record["IdLead"]);
            RecordType = (RecordType) Convert.ToInt32(Record["RecordType"]);
            if(RecordType == RecordType.Listing )
            {
                Title = Convert.ToString(Record["Title"]);
                IdRecord = Convert.ToString(Record["IdRecord"]);
                string[] parts = IdRecord.Split('-');
                if(parts.Length > 3)
                {
                    SEOUrl = String.Format("http://{0}/id/{1}-{2}", Website.WebsiteUrl, parts[2], parts[3]);
                }
                
            }
            Message = Convert.ToString(Record["Message"]);
            DateCreated = (!String.IsNullOrEmpty(Record["DateCreated"].ToString())) ? String.Format("{0} {1}", Convert.ToDateTime(Record["DateCreated"]).ToShortDateString(), Convert.ToDateTime(Record["DateCreated"]).ToShortTimeString()) : "";
            Message = Convert.ToString(Record["Message"]);
        }


    }

}