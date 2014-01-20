using System;
using System.Data;
using Gabriels.CRM.LeadCore;


namespace Gabriels.CRM.LeadManagement
{
    public class Lead : BaseLead
    {
        public string LastActive { get; set; }
        public int LeadStatus { get; set; }
        public int LeadType { get; set; }
        public bool IsRegistered { get; set; }
        public int ContactListingsCount { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        public SavedEntry[] SavedSearches { get; set; }
        public SavedEntry[] SavedListings { get; set; }
        public Activity[] Activities { get; set; }
        public ContactListing[] ContactListings { get; set; }

        public bool Valid
        {
            get { return IdLead > 0; }
        }

        public Lead(DataRow Record)
        {
            IdLead = Convert.ToInt32(Record["IdLead"]);
            Name = Convert.ToString(Record["Name"]);

            ContactIdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
            IdAccount = (Record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt32(Record["IdAccount"]) : 0;
            Email = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
            IdUser = (Record.Table.Columns.Contains("IdUser")) ? Convert.ToInt32(Record["IdUser"]) : 0; 
            IdAccountGroup = (Record.Table.Columns.Contains("IdAccountGroup")) ? Convert.ToInt32(Record["IdAccountGroup"]) : 0;
            Phone = (Record.Table.Columns.Contains("Phone")) ? Convert.ToString(Record["Phone"]) : "";
            Phone = !string.IsNullOrEmpty(Phone) ? Phone : "Not Available";
            IdWebsite = (Record.Table.Columns.Contains("IdWebsite")) ? Convert.ToInt32(Record["IdWebsite"]) : 0;
            LeadStatus = (Record.Table.Columns.Contains("IdLeadStatus")) ? Convert.ToInt32(Record["IdLeadStatus"]) : 0;
            LeadType = (Record.Table.Columns.Contains("IdLeadType")) ? Convert.ToInt32(Record["IdLeadType"]) : 0; 
            LastActive = (Record.Table.Columns.Contains("LastActive")) ? Convert.ToString(Record["LastActive"]) : "";
            if (!string.IsNullOrEmpty(LastActive))
            {
                LastActive = Convert.ToString(Convert.ToDateTime(Record["LastActive"]).ToShortDateString());
            }
            IsRegistered = IdUser > 0 ? true : false;
            if(!IsRegistered )
            {
                SavedListingsCount = 0;
                SavedSearchesCount = 0;
            }
            else
            {
                SavedListingsCount = (!Record.Table.Columns.Contains("SavedListingsCount")) ? 0 : Convert.ToInt32(Record["SavedListingsCount"]);
                SavedSearchesCount = (!Record.Table.Columns.Contains("SavedSearchesCount")) ? 0 : Convert.ToInt32(Record["SavedSearchesCount"]);
            }

            ContactListingsCount = (!Record.Table.Columns.Contains("ContactListingsCount")) ? 0 : Convert.ToInt32(Record["ContactListingsCount"]);
            
        }
        public Lead(){
        }
       

    } 
}
