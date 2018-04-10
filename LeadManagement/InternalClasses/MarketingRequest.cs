
using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class MarketingRequest
    {
        #region Fields and Properties


        public int IdListingMarketingRequest { get; set; }
        public string IdListing { get; set; }
        public string MarketingRequestData { get; set; }
        public string DateCreated { get; set; }
        public int CreatedBy { get; set; }
        public int Designer { get; set; }
        public string Comments { get; set; }
        public int ProcessStatus { get; set; }
        #endregion

        public MarketingRequest()
        {
        }

        public MarketingRequest(DataRow Record)
        {
            IdListingMarketingRequest = Convert.ToInt32(Record["IdListingMarketingRequest"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
            CreatedBy = Convert.ToInt32(Record["CreatedBy"]);
            Designer = Convert.ToInt32(Record["PreferredDesigner"]);
            Comments = Convert.ToString(Record["Comments"]);
            ProcessStatus = Convert.ToInt32(Record["ProcessStatus"]);
            MarketingRequestData = Convert.ToString(Record["MarketingRequestData"]);
            IdListing = Convert.ToString(Record["IdListing"]);
        }
    }
}