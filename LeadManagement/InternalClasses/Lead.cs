using System;
using System.Data;
using Gabriels.CRM.LeadCore;


namespace Gabriels.CRM.LeadManagement
{
    public class Lead : BaseLead
    {
        public string LastActive { get; set; }
        public Status LeadStatus { get; set; }
        public LeadType LeadType { get; set; }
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
            ContactIdAgent = Convert.ToString(Record["IdAgent"]);
            IdAccount = Convert.ToInt32(Record["IdAccount"]);
            Email = Convert.ToString(Record["Email"]);
            Name = Convert.ToString(Record["Name"]);
            IdUser = Convert.ToInt32(Record["IdUser"]);
            IdAccount = Convert.ToInt32(Record["IdAccount"]);
            IdAccountGroup = Convert.ToInt32(Record["IdAccountGroup"]);
            Phone = !string.IsNullOrEmpty(Record["Phone"].ToString()) ? Convert.ToString(Record["Phone"]) : "Not Available";
            IdWebsite = Convert.ToInt32(Record["IdWebsite"]);
            if (!string.IsNullOrEmpty(Record["LastActive"].ToString()))
            {
                LastActive = Convert.ToString(Convert.ToDateTime(Record["LastActive"]).ToShortDateString());
            }
            IsRegistered = Convert.ToInt32(Record["IdUser"]) > 0 ? true : false;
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
