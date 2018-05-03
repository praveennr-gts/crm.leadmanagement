using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;


namespace Gabriels.CRM.LeadManagement
{
    public class ServiceProviderReview
    {
        #region Fields and Properties
        public int IdServiceProviderReview { get; set; }
        public int IdServiceProvider { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
        public string DateCreated { get; set; }
        #endregion
        #region constructor
        public ServiceProviderReview(DataRow Record)
        {
            IdServiceProviderReview = (Record.Table.Columns.Contains("IdServiceProviderReview")) ? Convert.ToInt32(Record["IdServiceProviderReview"]) : 0;
            IdServiceProvider = (Record.Table.Columns.Contains("IdServiceProvider")) ? Convert.ToInt32(Record["IdServiceProvider"]) : 0;
            IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
            Rating = (Record.Table.Columns.Contains("Rating")) ? Convert.ToInt32(Record["Rating"]) : 0;
            Comments = (Record.Table.Columns.Contains("Comments")) ? Convert.ToString(Record["Comments"]) : "";
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "dddd, MMMM dd, yyyy") ?? String.Empty;
            AgentName = ""; //we will match the name for the whole collection
        }

        #endregion

    }
}