using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentDAL
	{
		Task<DomainInfo> GetDomainNameAsync(int idAppUser, bool isAgent = true);

		Task<int> SetDomainNameAsync(int idAppUser, string domainName, string stripeSessionId,
			bool sslCertificateEnabled, bool isOwnDomain, bool isAgent = true);

		Task<bool> GetAgentWebsiteDomainStatusCheck(int idAppUser, bool isAgent = true);

		Task<BrokerWebsiteDomainInfo> GetBrokerWebsiteDomainNameAsync(int idAppUser);

		Task<int> SetBrokerWebsiteDomainNameAsync(int idAppUser, string domainName, string sslCertificateFileName, string sslCertificateFilePath);
    }
}
