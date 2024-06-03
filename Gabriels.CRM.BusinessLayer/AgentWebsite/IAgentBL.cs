using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentBL
	{
		Task<AgentDomain> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName, string stripeSessionId, bool sslCertificateEnabled, bool isOwnDomain);

		Task<bool> GetAgentWebsiteDomainStatusCheckAsync();        
    }
}
