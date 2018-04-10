using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;


namespace Gabriels.CRM.LeadManagement
{
    public class MyPortfolioUser
    {
        #region Fields and Properties
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string IdLead { get; set; }
        public int IdUser { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        public string DateRegistered { get; set; }
        public string DateLastActive { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }

        #endregion

        #region Constructor
        public MyPortfolioUser(DataRow Record)
        {
            Name = Record["Name"].ToString();
            Phone = Record["Phone"].ToString();
            Email = Record["Email"].ToString();
            IdLead = (Record["IdLead"] is DBNull) ? null : Record["IdLead"].ToString();
            IdUser = Convert.ToInt32(Record["IdUser"]);
            SavedListingsCount = (!Record.Table.Columns.Contains("SavedListingsCount") || Record["SavedListingsCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedListingsCount"]);
            SavedSearchesCount = (!Record.Table.Columns.Contains("SavedSearchesCount") || Record["SavedSearchesCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedSearchesCount"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateRegistered = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
			DateLastActive = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateLastActive"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            IdAgent = (!Record.Table.Columns.Contains("IdAgent") || Record["IdAgent"] is DBNull) ? null : Convert.ToString(Record["IdAgent"]);
        }
        #endregion
    }
}