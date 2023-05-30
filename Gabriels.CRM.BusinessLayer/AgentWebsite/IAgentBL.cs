using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IAgentBL
	{
		Task<string> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName, string stripeSessionId, bool sslCertificateEnabled, bool isOwnDomain);
	}
}
