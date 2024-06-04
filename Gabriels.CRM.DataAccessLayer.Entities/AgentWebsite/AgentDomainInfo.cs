using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
    public class AgentDomainInfo : DomainInfo
    {
        public string SubDomainName { get; set; }

        public bool IsYourDomain { get; set; }
    }
}
