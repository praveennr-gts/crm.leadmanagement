using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class PropertyWebsite
    {

        public int IdPropertyWebsite { get; set; }
        public int ProcessStatus { get; set; }
        public int IdTemplate { get; set; }
        public String WebsiteUrl { get; set; }
        public String OpenHousePortalUrl { get; set; }
        public String DedicatedDomain { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string SiteSettings { get; set; }
        public string ResponseLog { get; set; }

        

        public PropertyWebsite(DataRow Record)
        {
            IdPropertyWebsite = (Record.Table.Columns.Contains("IdPropertyWebsite")) ? Convert.ToInt32(Record["IdPropertyWebsite"]) : -1;
            ProcessStatus = (Record.Table.Columns.Contains("ProcessStatus")) ? Convert.ToInt32(Record["ProcessStatus"]) : -1;
            IdTemplate = (!Record.Table.Columns.Contains("IdTemplate") || Record["IdTemplate"] is DBNull) ? -1 : Convert.ToInt32(Record["IdTemplate"]);
            WebsiteUrl = (Record.Table.Columns.Contains("WebsiteUrl")) ? Convert.ToString(Record["WebsiteUrl"]) : "";
            OpenHousePortalUrl = (Record.Table.Columns.Contains("WebsiteUrl")) ? Convert.ToString(Record["WebsiteUrl"]).Replace(".listings.", ".openhouse.").Replace(".properties.",".openhouse.") : "";
            DedicatedDomain = (Record.Table.Columns.Contains("DedicatedDomain")) ? Convert.ToString(Record["DedicatedDomain"]) : null;
            Username = (Record.Table.Columns.Contains("Username")) ? Convert.ToString(Record["Username"]) : "";
            Password = (Record.Table.Columns.Contains("Password")) ? Convert.ToString(Record["Password"]) : "";
            ResponseLog = (Record.Table.Columns.Contains("ResponseLog")) ? Convert.ToString(Record["ResponseLog"]) : "";
            SiteSettings = (Record.Table.Columns.Contains("SiteSettings")) ? Convert.ToString(Record["SiteSettings"]) : "";
            SiteSettings = String.IsNullOrEmpty(SiteSettings) ? "[]" : SiteSettings;        
        }
        public PropertyWebsite(int Status, int IdWebsite = -1, string Url = null, string DomainName=null, string User = null, string Pwd = null, string Log = null, int IdTemplate = -1)
        {
            ProcessStatus = Status;
            IdPropertyWebsite = IdWebsite;
            WebsiteUrl = Url;
            Username = User;
            Password = Pwd;
            ResponseLog = Log;
            DedicatedDomain = DomainName;
            SiteSettings = "[]";
        }
    }

    public class GenerateWebsiteStatusResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public string TimeStamp { get; set; }
        public String WebsiteUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}