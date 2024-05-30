using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IAgentBL
	{
		Task<Domain> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName, string stripeSessionId, bool sslCertificateEnabled, bool isOwnDomain);

		Task<bool> GetAgentWebsiteDomainStatusCheck();

        Task<BrokerWebsiteDomain> GetBrokerWebsiteDomainNameAsync();

        Task<bool> SetBrokerWebsiteDomainNameAsync(string domainName, string sslCertificateFileName, string sslCertificateFilePath);
    }
}
