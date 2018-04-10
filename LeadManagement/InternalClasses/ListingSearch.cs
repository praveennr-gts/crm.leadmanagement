using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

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

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
	        DateUnsubscribed = Record.Table.Columns.Contains("DateUnsubscribed")
								? timezoneBL.ConvertDateTimeToString(
									timezoneBL.ConvertToLocalDateTime(Record["DateUnsubscribed"],
										AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy")
								: String.Empty;

            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
            Frequency = Convert.ToInt32(Record["Frequency"]);
            Active = Convert.ToInt32(Record["Active"]) == 1? "Y":"N";
            //SerializedFilters = Convert.ToString(Record["SerializedFilters"]);
            SerializedFilters = ListingAlertSearchParametersConverter.ToJSON(Convert.ToString(Record["SerializedSearchParameters"]));

        }

        #endregion
    }
}