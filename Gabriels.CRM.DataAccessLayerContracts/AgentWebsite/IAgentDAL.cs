using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentDAL
	{
		Task<DomainInfo> GetDomainNameAsync(int idAppUser);

		Task<int> SetDomainNameAsync(int idAppUser, string domainName, string stripeSessionId, bool sslCertificateEnabled, bool isOwnDomain);

		Task<bool> GetAgentWebsiteDomainStatusCheck (int idAppUser);
	}
}
