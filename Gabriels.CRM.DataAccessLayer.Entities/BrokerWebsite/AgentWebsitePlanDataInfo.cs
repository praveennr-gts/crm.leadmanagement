using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
    public class AgentWebsitePlanDataInfo : IEntity
    {
        public int SubscriptionPlanType { get; set; }
        public bool AddSSLCertificate { get; set; }
        public DateTime? SubscriptionExpirationDate { get; set; }
    }
}
