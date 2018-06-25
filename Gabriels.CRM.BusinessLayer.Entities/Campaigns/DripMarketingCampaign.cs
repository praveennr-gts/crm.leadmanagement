using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Campaigns
{
    public class DripMarketingCampaign:Campaign
    {
        public int IdDripMarketingWorkflow { get; set; }
        public string DripMarketingWorkflowName { get; set; }
        public string Description { get; set; }
        public int IdLead { get; set; }
        public string IdListing { get; set; }
        public string LeadName { get; set; }
        public List<int> IdContacts { get; set; }
        public string StartDate { get; set; }
        public int MaxSequence { get; set; }
        public int Sequence { get; set; }

    }
}
