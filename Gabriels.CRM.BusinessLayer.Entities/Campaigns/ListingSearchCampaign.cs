
using System.Collections.Generic;
namespace Gabriels.CRM.BusinessLayer.Entities.Campaigns
{
    public class ListingSearchCampaign:Campaign
    {
        public int Frequency { get; set; }
        public string SerializedFilters { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        public List<int> IdContacts { get; set; }
        public string DateUnsubscribed { get; set; }

    }
}
