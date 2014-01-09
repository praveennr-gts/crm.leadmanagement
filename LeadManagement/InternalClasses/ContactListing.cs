using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactListing
    {
        public string IdRecord { get; set; }
        public string Title { get; set; }
        public string SEOUrl { get; set; }
        public string Message { get; set; }
        
        public ContactListing(DataRow Record )
        {
            this.IdRecord = Convert.ToString(Record["IdRecord"]);
            this.Title = Convert.ToString(Record["Title"]);
            this.SEOUrl = Convert.ToString(Record["SEOUrl"]);
            this.Message = Convert.ToString(Record["Message"]);
        }


    }

}