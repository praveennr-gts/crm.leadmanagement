using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
    public class AgentDomain : Domain
    {
        public string SubDomainName { get; set; }

        public bool IsYourDomain { get; set; }
    }
}
