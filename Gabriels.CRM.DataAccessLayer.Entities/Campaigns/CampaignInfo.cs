using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Campaigns
{
    public class CampaignInfo
    {
        public int IdCampaign { get; set; }
        public string CampaignName { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string CreatorName { get; set; }
        public int Type { get; set; }
        public string Active { get; set; }

        public int EmailSent { get; set; }
        public int EmailOpened { get; set; }

        public int EmailClicked { get; set; }
        public int EmailUnsubscribed { get; set; }
    }
}
