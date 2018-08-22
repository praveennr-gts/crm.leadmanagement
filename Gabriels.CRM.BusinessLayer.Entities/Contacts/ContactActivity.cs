using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
    public class ContactActivity
    {
	    public int IdLeadActivity { get; set; }
	    public int Type { get; set; }
        public string DisplayType { get; set; }
        public string Description { get; set; }
        public string ContactName { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public string ActivityDoneBy { get; set; }
        public string DateCreated { get; set; }
        public string Comments { get; set; }
        public string ValidationStatus { get; set; }
        public int IdCampaignEmail { get; set; }
        public int IdDripEmail { get; set; }
	    public bool HasEmailPreviewData { get; set; }

    }
}
