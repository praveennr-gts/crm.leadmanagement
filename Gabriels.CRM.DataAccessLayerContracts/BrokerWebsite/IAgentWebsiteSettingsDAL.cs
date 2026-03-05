using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IAgentWebsiteSettingsDAL
	{
		Task<string> GetDefaultPayloadAsync();

		Task<int> ActivateAsync(int idWebsite, string idAgent, bool isTeam);

		Task<int> DeActivateAsync(int idWebsite, string idAgent);

		Task<AgentWebsitePlanDataInfo> GetAgentWebsitePlanByIdAgentAsync(string idAgent);

    }
}
