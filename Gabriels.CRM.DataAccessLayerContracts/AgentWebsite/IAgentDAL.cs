using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentDAL
	{
		Task<string> GetDomainNameAsync(int idAppUser);

		Task<int> SetDomainNameAsync(int idAppUser, string domainName, string stripeSessionId, bool sslCertificateEnabled, bool isOwnDomain);
	}
}
