using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Script.Serialization;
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
        public SavedEntry[] SavedSearches { get; set; }
        public SavedEntry[] SavedListings { get; set; }
        public bool Valid
        {
            get { return this.IdLead > 0; }
        }

        public Lead(DataRow Record)
        {
            this.IdLead = Convert.ToInt32(Record["IdLead"]);
            this.ContactIdAgent = Convert.ToString(Record["IdAgent"]);
            this.IdAccount = Convert.ToInt32(Record["IdAccount"]);
            this.Email = Convert.ToString(Record["Email"]);
            this.Name = Convert.ToString(Record["Name"]);
            this.IdUser = Convert.ToInt32(Record["IdUser"]);
            this.IdAccount = Convert.ToInt32(Record["IdAccount"]);
            this.IdAccountGroup = Convert.ToInt32(Record["IdAccountGroup"]);
            this.Phone = !string.IsNullOrEmpty(Record["Phone"].ToString()) ? Convert.ToString(Record["Phone"]) : "Not Available";
            this.IdWebsite = Convert.ToInt32(Record["IdWebsite"]);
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
                this.SavedListingsCount = (!Record.Table.Columns.Contains("SavedListingsCount")) ? 0 : Convert.ToInt32(Record["SavedListingsCount"]);
                this.SavedSearchesCount = (!Record.Table.Columns.Contains("SavedSearchesCount")) ? 0 : Convert.ToInt32(Record["SavedSearchesCount"]);
            }

            this.ContactListingsCount = (!Record.Table.Columns.Contains("ContactListingsCount")) ? 0 : Convert.ToInt32(Record["ContactListingsCount"]);
            
        }
        public Lead()
        {
        }

        public void SetContactListings(){
             //
             if (this.IdLead > 0)
             {
                 SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", this.IdLead )
                                        };
                 try
                 {
                     DataSet listings = DbHelperSQL.RunProcedure("usp_CRM_GetContactListings", parameters, "Listings");
                     //not sure why its many listings the idlead and idrecord is one lookup
                     if (listings.Tables.Count > 0)
                     {
                         DataRowCollection rows = listings.Tables[0].Rows;
                         //the id is unique identifier we should have one lead
                         if (rows.Count > 0)
                         {
                             DataRow record = rows[0];
                             this.IdRecord = Convert.ToString(record["IdRecord"]);
                             this.Title = Convert.ToString(record["Title"]);
                             this.SEOUrl = Convert.ToString(record["SEOUrl"]);
                         }
                         this.ContactListingsCount = rows.Count;
                     }
                 }
                 catch (Exception ex)
                 {
                     ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead GetContactListings  IdLead={0}", this.IdLead), ex));
                 }
             }
        }
        public  void SetSavedEntries(EntryType Type, string WebsiteUrl)
        {
            List<SavedEntry> entries = new List<SavedEntry>();
            if (this.IdLead > 0 && this.IdUser > 0 && this.IdWebsite > 0)
            {
                SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdUser", this.IdUser),
                                            new SqlParameter("@IdWebsite", this.IdWebsite),
                                            new SqlParameter("@EntryType", (Type == EntryType.Listing)?"Listing":"Search")
                                        };
                try
                {
                    DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetSavedEntries", parameters, (Type == EntryType.Listing) ? "Listing" : "Search");
                    entries.AddRange(from DataRow row in result.Tables[0].Rows select new SavedEntry(row, Type, WebsiteUrl));
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead Saved Entries IdUser={0} IdWebsite={1}", this.IdUser, this.IdWebsite), ex));

                }
            }
            if(Type == EntryType.Listing)
            {
                SavedListings = entries.ToArray();
                SavedListingsCount = entries.Count;
            }
            else
            {
                SavedSearches = entries.ToArray();
                SavedSearchesCount = entries.Count();
            }

        }
        public  string Serialize()
        {
            return new JavaScriptSerializer().Serialize(this);
        }

    } 
}
