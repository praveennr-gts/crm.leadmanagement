using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite
{
    public class AgentWebsitePlanData
    {
        public int SubscriptionPlanType { get; set; }
        public bool AddSSLCertificate { get; set; }
        public string SubscriptionExpirationDate { get; set; }
    }
}
