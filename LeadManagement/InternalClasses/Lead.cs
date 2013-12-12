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
            this.Phone = Convert.ToString(Record["Phone"]);
            this.LastActive = Convert.ToString(Record["LastActive"]);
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
           
        }

        public  List<SavedEntry> GetSavedEntries(int UserId, int WebsiteId, EntryType Type)
        {
            List<SavedEntry> entries = new List<SavedEntry>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdUser", UserId),
                                            new SqlParameter("@IdAccount", WebsiteId),
                                            new SqlParameter("@EntryType", (Type == EntryType.Listing)?"Listing":"Search")
                                        };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetSavedEntries", parameters, "Listings");
                entries.AddRange(from DataRow row in result.Tables[0].Rows select new SavedEntry(row));
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead Saved Entries IdUser={0} IdWebsite={1}", IdUser, IdWebsite), ex));
             
            }
            return entries;

        }

    } 
}
