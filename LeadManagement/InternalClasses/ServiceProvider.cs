using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;


namespace Gabriels.CRM.LeadManagement
{
    public class ServiceProvider
    {
        #region Fields and Properties
        public int IdServiceProvider { get; set; }
        public int IdServiceProviderCategory { get; set; }
        public string Category { get; set; }
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }
        public string Company { get; set; }
        public string Website { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ExtraInfo { get; set; }
        public string Tag { get; set; }
        public string DateCreated { get; set; }
        public bool Active { get; set; }
        public float AverageRating { get; set; }
        public int TotalRating { get; set; }
        #endregion
        #region constructor
           public ServiceProvider( DataRow Record)
           {
               IdServiceProvider = (Record.Table.Columns.Contains("IdServiceProvider")) ? Convert.ToInt32(Record["IdServiceProvider"]) : 0;
               IdServiceProviderCategory = (Record.Table.Columns.Contains("IdServiceProviderCategory")) ? Convert.ToInt32(Record["IdServiceProviderCategory"]) : 0;
               IdAccount = (Record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt32(Record["IdAccount"]) : 0;
               IdAccountGroup = (Record.Table.Columns.Contains("IdAccountGroup")) ? Convert.ToInt32(Record["IdAccountGroup"]) : 0;
               Category = (Record.Table.Columns.Contains("Category")) ? Convert.ToString(Record["Category"]) : "";
               Company = (Record.Table.Columns.Contains("Company")) ? Convert.ToString(Record["Company"]) : "";
               Website = (!Record.Table.Columns.Contains("Website") || Record["Website"] is DBNull)  ? "": Convert.ToString(Record["Website"]);
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
               Email = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
               Phone = (Record.Table.Columns.Contains("Phone")) ? Convert.ToString(Record["Phone"]) : "";
               ExtraInfo = (Record.Table.Columns.Contains("ExtraInfo")) ? Convert.ToString(Record["ExtraInfo"]) : "";
			   var timezoneBL = Container.Resolve<ITimeZoneBL>();
			   DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
               Active = (Record.Table.Columns.Contains("Active")) &&
                        (Convert.ToString(Record["Active"]).ToUpper() == "Y" ? true : false);
               Tag = (Record.Table.Columns.Contains("Tag")) ? Convert.ToString(Record["Tag"]).ToUpper() : "";
               AverageRating = (Record.Table.Columns.Contains("AverageRating")) ? float.Parse(Record["AverageRating"].ToString()) : 0;
               TotalRating = (Record.Table.Columns.Contains("TotalRating")) ? int.Parse(Record["TotalRating"].ToString()) : 0;
           }

       #endregion

    }
}