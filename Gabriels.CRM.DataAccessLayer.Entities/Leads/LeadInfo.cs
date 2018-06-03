using System;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayer.Entities.Leads
{
    public class LeadInfo : ContactInfo
    {
        public int IdUser { get; set; }
        public int IdWebsite { get; set; }
		public DateTime? LastActive { get; set; }
        public string LeadStatusName { get; set; }
        public bool IsRegistered { get; set; }
        public int ContactListingsCount { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        public int ListingSearchesCount { get; set; }
        public string LeadTypeName { get; set; }       
        public string LeadRoutingVerificationCode { get; set; }
        public string RecommendedLeadToken { get; set; }
        public string Flag { get; set; }
        public string Comments { get; set; }
        public int LeadStatus { get; set; }
        public int LeadType { get; set; }
    } 
}
