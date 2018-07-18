using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class LatestLeadMessage
    {
        public string Name { get; set; }
        public int IdLead { get; set; }
        public int IdContact { get; set; }
        public string Message { get; set; }
        public RecordType RecordType { get; set; }
        public string Title { get; set; }
        public string IdRecord { get; set; }
        public string SEOUrl { get; set; }
        public string LeadAggregationSource { get; set; }
        public string DateCreated { get; set; }
       
        public LatestLeadMessage(DataRow Record, Website Website)
        {
            Name = String.IsNullOrEmpty(Convert.ToString(Record["Name"]).Trim()) ? "[no name]" : Convert.ToString(Record["Name"]).Trim();
            IdLead = Convert.ToInt32(Record["IdLead"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            RecordType = (RecordType) Convert.ToInt32(Record["RecordType"]);
            if(RecordType == RecordType.Listing )
            {
                Title = Convert.ToString(Record["Title"]);
                IdRecord = Convert.ToString(Record["IdRecord"]);

                if (!String.IsNullOrEmpty(Convert.ToString(Record["PropertyLink"])))
                {
                    LeadAggregationSource = IdRecord.Split('-')[0];
                    SEOUrl = Convert.ToString(Record["PropertyLink"]); //(trulia, zellow, etc...)
                }
                else
                {
                    LeadAggregationSource = Website.WebsiteName;
                    string[] parts = IdRecord.Split('-');
                    SEOUrl = parts.Length > 3 ?
                        String.Format("http://{0}/id/{1}-{2}", Website.WebsiteUrl, parts[2], parts[3]) :
                        String.Format("http://{0}/id/{1}", Website.WebsiteUrl, IdRecord);
                }
                LeadAggregationSource = LeadAggregationSource.ToUpper();
            }

            Message = Convert.ToString(Record["Message"]);

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt") ?? String.Empty;
        }


    }

}