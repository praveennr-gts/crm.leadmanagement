using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class LogMPSEmail
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public string DateCreated { get; set; }
        public LogMPSEmail(DataRow Record)
        {
            Subject = Convert.ToString(Record["Subject"]);
            Body = Convert.ToString(Record["Body"]); 

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
        }

}
    public class ContactListing
    {
        public string IdRecord { get; set; }
        public string Title { get; set; }
        public string DisplayTitle { get; set; }
        public RecordType RecordType { get; set; }
        public string ReferrerUrl { get; set; }
        public string Message { get; set; }
        public string SEOUrl { get; set; }
        public string Channel { get; set; }
        public string PropertyThumbnail { get; set; }
        public string DateCreated { get; set; }
        public int IdLogMPSEmail { get; set; }
        public int IdLeadRecordAssociation { get; set; }
        public ContactListing(DataRow Record, string WebsiteUrl )
        {
            IdRecord = Convert.ToString(Record["IdRecord"]);
            Title = Convert.ToString(Record["Title"]);
            DisplayTitle = Title;
            RecordType = (RecordType) Convert.ToInt32(Record["RecordType"]);
            ReferrerUrl = Convert.ToString(Record["ReferrerUrl"]);
            Message = Convert.ToString(Record["Message"]);
            PropertyThumbnail = Convert.ToString(Record["PropertyThumbnail"]);
            Channel = Convert.ToString(Record["Channel"]);
            
            if (RecordType == RecordType.Broker)
            {
                Channel = "Broker or Office";
                
            }
            else if(RecordType == RecordType.Agent)
            {
                Channel = "Associates";                
            }           

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));

            IdLogMPSEmail = Convert.ToInt32(Record["IdLogMPSEmail"]);
            switch (RecordType)
            {
                case RecordType.Listing:
                    if(!String.IsNullOrEmpty(Convert.ToString(Record["PropertyLink"])))
                    {
                        SEOUrl = Convert.ToString(Record["PropertyLink"]); //(trulia, zellow, etc...)
                    }
                    else
                    {

                        string[] parts = IdRecord.Split('-');
                        SEOUrl = parts.Length > 3 ?
                            String.Format("http://{0}/id/{1}-{2}", WebsiteUrl, parts[2], parts[3]) :
                            String.Format("http://{0}/id/{1}", WebsiteUrl, IdRecord);
                    }                 
                    
                    break;
                case RecordType.Broker:
                case RecordType.Agent:
                    SEOUrl = string.IsNullOrEmpty(ReferrerUrl) ? "" : ReferrerUrl;
                    break;
            }
            IdLeadRecordAssociation = (!Record.Table.Columns.Contains("IdLeadRecordAssociation") || Record["IdLeadRecordAssociation"] is DBNull) ? 0 : Convert.ToInt32(Record["IdLeadRecordAssociation"]);
        }


    }

    public class ContactListingInfo
    {
        public string IdListing { get; set; }
        public string ListingAddress { get; set; }
       
        public ContactListingInfo(DataRow Record)
        {
            IdListing = Convert.ToString(Record["IdRecord"]);
            ListingAddress = Convert.ToString(Record["ListingAddress"]);
           
        }


    }
}