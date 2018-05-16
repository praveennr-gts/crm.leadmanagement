using System;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{

    public class LeadWrapper
    {

        public string Email { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Tag { get; set; }
        public string LastActive { get; set; }
        public int LeadStatus { get; set; }
        public int LeadType { get; set; }
        public string LeadStatusName { get; set; }
        public string AgentName { get; set; }
        public string IdAgent { get; set; }
        public int IdLead { get; set; }
        public int IdContact { get; set; }
        public int ContactListingsCount { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        public int ListingSearchesCount { get; set; }
        public bool IsRegistered { get; set; }
        public int IdUser { get; set; }
        public string LeadTypeName { get; set; }
        public string Flag { get; set; }
        public string ExtraInfo { get; set;  }
        
    }
    
    public class Lead : Contact
    {

        /// <summary>
        /// IdLead generated for the lead in db
        /// </summary>
        //public int  IdLead { get; set; }

        /// <summary>
        /// IdLead generated for the lead in db
        /// </summary>
        public int IdUser { get; set; }

       
        /// <summary>
        /// IdWebsite - comes as part of a listing id
        /// </summary>
        public int IdWebsite { get; set; }

        public string LastActive { get; set; }
        
        public string LeadStatusName { get; set; }
        
        public bool IsRegistered { get; set; }
        public int ContactListingsCount { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        public int ListingSearchesCount { get; set; }
        public SavedEntry[] SavedSearches { get; set; }
        public SavedEntry[] SavedListings { get; set; }
        public Activity[] Activities { get; set; }
        public ContactListing[] ContactListings { get; set; }
        public Campaign[] Campaigns { get; set; }
        public ListingSearchCampaign[] ListingSearchCampaigns { get; set; }
        public DripMarketingCampaign[] DripMarketingCampaigns { get; set; }
        public CalendarEvent[] CalendarEvents { get; set; }
        public string LeadTypeName { get; set; }       
        public string LeadRoutingVerificationCode { get; set; }
        public string RecommendedLeadToken { get; set; }

        public string Flag { get; set; }
        public string Comments { get; set; }
        public int LeadStatus { get; set; }
        public int LeadType { get; set; }

        public LeadWrapper ToWrapper()
        {
            LeadWrapper lw = new LeadWrapper();
            lw.Name = Name;
            lw.Phone = Phone;
            lw.Tag = Tag;
            lw.Email = Email;
            lw.IsRegistered = IsRegistered;
            lw.LeadType = LeadType;
            lw.AgentName = AgentName;
            lw.ContactListingsCount = ContactListingsCount;
            lw.IdAgent = IdAgent;
            lw.IdLead = IdLead;
            lw.IdContact = IdContact;
            lw.IdUser = IdUser;
            lw.LastActive = LastActive;
            lw.LeadStatus = LeadStatus;
            lw.LeadStatusName = LeadStatusName;
            lw.LeadTypeName = LeadTypeName;
            lw.SavedListingsCount = SavedListingsCount;
            lw.SavedSearchesCount = SavedSearchesCount;
            lw.ListingSearchesCount = ListingSearchesCount;
            lw.Flag = Flag;
            lw.ExtraInfo = ExtraInfo;
            //lw.ContactFlag = ContactFlag;
            return lw;
        }
       
        public Lead(DataRow Record):base(Record)
        {

            //these are the field that will be returned along the contact new details when @IncludeLeadDetails is passed to it
            //IdLeadStatus, IdLeadType, LeadFlag, ContactListingsCount, SavedListingsCount, SavedSearchesCount, ListingSearchesCount

            try
            {
                //(!Record.Table.Columns.Contains("IdAttachment") || Record["IdAttachment"] is DBNull)

                IdLead = Convert.ToInt32(Record["IdLead"]);

                IdUser = (!Record.Table.Columns.Contains("IdUser") || Record["IdUser"] is DBNull) ? 0: Convert.ToInt32(Record["IdUser"]);

                IdWebsite = (!Record.Table.Columns.Contains("IdWebsite") || Record["IdWebsite"] is DBNull) ? 0 : Convert.ToInt32(Record["IdWebsite"]);

                LeadStatus = (!Record.Table.Columns.Contains("IdLeadStatus") || Record["IdLeadStatus"] is DBNull) ? 0 : Convert.ToInt32(Record["IdLeadStatus"]);
                LeadType = (!Record.Table.Columns.Contains("IdLeadType") || Record["IdLeadStatus"] is DBNull) ? 0 : Convert.ToInt32(Record["IdLeadType"]);
                LeadTypeName = "";
                LeadStatusName = (!Record.Table.Columns.Contains("LeadStatusName") || Record["LeadStatusName"] is DBNull) ? "" : Convert.ToString(Record["LeadStatusName"]);
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
                LastActive = (Record.Table.Columns.Contains("LastActive")) ?
                    timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["LastActive"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty :
                    String.Empty;
                    
                LeadRoutingVerificationCode = (!Record.Table.Columns.Contains("LeadRoutingVerificationCode") || Record["LeadRoutingVerificationCode"] is DBNull) ? "": Convert.ToString(Record["LeadRoutingVerificationCode"]);
                RecommendedLeadToken = (!Record.Table.Columns.Contains("RecommendedLeadToken") || Record["RecommendedLeadToken"] is DBNull) ? "":Convert.ToString(Record["RecommendedLeadToken"]);
                IsRegistered = IdUser > 0 ? true : false;
                if (!IsRegistered)
                {
                    SavedListingsCount = 0;
                    SavedSearchesCount = 0;
                }
                else
                {
                    SavedListingsCount = (!Record.Table.Columns.Contains("SavedListingsCount") || Record["SavedListingsCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedListingsCount"]);
                    SavedSearchesCount = (!Record.Table.Columns.Contains("SavedSearchesCount") || Record["SavedSearchesCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedSearchesCount"]);
                }

                ContactListingsCount = (!Record.Table.Columns.Contains("ContactListingsCount") || Record["ContactListingsCount"] is DBNull) ? 0 : Convert.ToInt32(Record["ContactListingsCount"]);
                ListingSearchesCount = (!Record.Table.Columns.Contains("ListingSearchesCount") || Record["ListingSearchesCount"] is DBNull) ? 0 : Convert.ToInt32(Record["ListingSearchesCount"]);

                Flag = (!Record.Table.Columns.Contains("LeadFlag")|| Record["LeadFlag"] is DBNull) ? "":Convert.ToString(Record["LeadFlag"]);

                if (!String.IsNullOrEmpty(Flag))
                {
                    string[] flags = Flag.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                    Flag = String.Format(",{0},", String.Join(",", flags));
                }

            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Lead Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }

        }
        public Lead():base(){
        }
       

    } 

    public class FollowUpLead
    {
        public string Name { get; set; }
        public int LeadStatus { get; set; }
        public int IdLead { get; set; }
        public int LastActiveDaysElapsed { get; set; }
        public FollowUpLead(DataRow Record)
        {
            IdLead = Convert.ToInt32(Record["IdLead"]);
            Name = Convert.ToString(Record["Name"]);
            LastActiveDaysElapsed = Convert.ToInt32(Record["LastActiveDaysElapsed"]);
            LeadStatus = Convert.ToInt32(Record["IdLeadStatus"]);
        }
        public FollowUpLead()
        {
        }
    }
}
