using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{
    public class AppUserInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int IdAppUser { get; set; }
        public string Email { get; set; }
        public string IdRecord { get; set; }
        public string PermissionGroupName { get; set; }
        public int IdPermissionGroup { get; set; }
        public int RecordType { get; set; }
        public string RecordTypeDisplay { get; set; }
        public bool Active { get; set; }
        public bool LeadRoutingEnabled { get; set; }

        public AppUserInfo()
        {
        }
        public AppUserInfo(DataRow Record)
        {
            FirstName = (Record.Table.Columns.Contains("FirstName")) ? Convert.ToString(Record["FirstName"]) : "";
            LastName = (Record.Table.Columns.Contains("LastName")) ? " " + Convert.ToString(Record["LastName"]) : "";
            IdAppUser = (Record.Table.Columns.Contains("IdAppUser")) ? Convert.ToInt32(Record["IdAppUser"]) : -1;
            Email = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
            IdRecord = (Record.Table.Columns.Contains("IdRecord")) ? Convert.ToString(Record["IdRecord"]) : "";
            PermissionGroupName = "";
            IdPermissionGroup = (Record.Table.Columns.Contains("IdPermissionGroup")) ? Convert.ToInt32(Record["IdPermissionGroup"]) : 0;
            RecordType = (Record.Table.Columns.Contains("RecordType")) ? Convert.ToInt32(Record["RecordType"]) : 0;
            Active = (Record.Table.Columns.Contains("Active")) && Convert.ToString(Record["Active"]) =="Y";
            LeadRoutingEnabled = (Record.Table.Columns.Contains("LeadRoutingEnabled")) && Convert.ToString(Record["LeadRoutingEnabled"]) == "Y";
            
        }
    }

}
