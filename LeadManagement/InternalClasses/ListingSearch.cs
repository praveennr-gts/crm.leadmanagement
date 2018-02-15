using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class ListingSearchCampaign : Campaign
    {
        #region Fields and Properties

        public int Frequency { get; set; }
        public string SerializedFilters { get; set; }
        public string OriginalSerializedFilters { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }


        public List<int> IdContacts { get; set; }
        public string DateUnsubscribed { get; set; }
       
        
        #endregion
        #region Constructor
        public ListingSearchCampaign():base()
        {
        }

        public ListingSearchCampaign(DataRow Record)
            : base(Record, CampaignType.ListingSearch)
        {
            IdContacts = new List<int> {Convert.ToInt32(Record["IdContact"])};
            DateUnsubscribed = (Record.Table.Columns.Contains("DateUnsubscribed")) ? ((Record["DateUnsubscribed"] is DBNull) ? null : Convert.ToDateTime(Record["DateUnsubscribed"]).ToShortDateString()) : "";
            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
            Frequency = Convert.ToInt32(Record["Frequency"]);
            //SerializedFilters = Convert.ToString(Record["SerializedFilters"]);

            SerializedFilters = ListingAlertSearchParametersConverter.ToJSON(ListingAlertSearchParametersConverter.ToXml(Convert.ToString(Record["SerializedFilters"])));
            OriginalSerializedFilters = Convert.ToString(Record["SerializedFilters"]);


        }

        #endregion
    }
}