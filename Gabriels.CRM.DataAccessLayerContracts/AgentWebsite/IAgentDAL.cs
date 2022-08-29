using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentDAL
	{
		Task<string> GetDomainNameAsync(int idAppUser);

		Task<bool> SetDomainNameAsync(int idAppUser, string domainName);
	}
}
