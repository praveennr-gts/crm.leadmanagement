using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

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

        public Lead(DataRow Record, View RecordView = View.Result)
        {
            this.IdLead = Convert.ToInt32(Record["IdLead"]);
            this.ContactIdAgent = Convert.ToString(Record["IdAgent"]);
            this.IdAccount = Convert.ToInt32(Record["IdAccount"]);
            this.Email = Convert.ToString(Record["Email"]);
            this.Name = Convert.ToString(Record["Name"]);
         
            this.Phone = !string.IsNullOrEmpty(Record["Phone"].ToString()) ? Convert.ToString(Record["Phone"]) : "Not Available";

            if (!string.IsNullOrEmpty(Record["LastActive"].ToString()))
            {
                this.LastActive = Convert.ToString(Convert.ToDateTime(Record["LastActive"]).ToShortDateString());
            }
            
            this.IsRegistered = Convert.ToInt32(Record["IdUser"]) > 0 ? true : false;
            if(!this.IsRegistered )
            {
                this.SavedListingsCount = 0;
                this.SavedSearchesCount = 0;

            }
            else
            {
                this.SavedListingsCount = Convert.ToInt32(Record["SavedListingsCount"]);
                this.SavedSearchesCount = Convert.ToInt32(Record["SavedSearchesCount"]);
            }
            this.ContactListingsCount = Convert.ToInt32(Record["ContactListingsCount"]);
            if(RecordView==View.Detail)
            {
                //call the procedures to get details of the leads... savedlistings collectio
                //call the procedures to get saved listings...
            }
        }
        public Lead(int LeadId)
        {
           //get the lead by idlead
           //set it and call get savedentries for searches and listings

           
        }

        public  List<SavedEntry> GetSavedEntries(EntryType Type)
        {
            List<SavedEntry> entries = new List<SavedEntry>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdUser", this.IdUser),
                                            new SqlParameter("@IdAccount", this.IdWebsite),
                                            new SqlParameter("@EntryType", (Type == EntryType.Listing)?"Listing":"Search")
                                        };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetSavedEntries", parameters, (Type == EntryType.Listing) ? "Listing" : "Search");
                entries.AddRange(from DataRow row in result.Tables[0].Rows select new SavedEntry(row, Type));
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead Saved Entries IdUser={0} IdWebsite={1}", this.IdUser, this.IdWebsite), ex));
             
            }
            return entries;

        }

    } 
}
