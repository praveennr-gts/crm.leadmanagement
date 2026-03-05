using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IAgentWebsiteSettingsBL
	{
		Task<string> GetDefaultPayloadAsync();

		Task<bool> ActivateAsync(string idAgent, bool isTeam);

		Task<bool> DeActivateAsync(string idAgent);

		Task<AgentWebsitePlanData> GetAgentWebsitePlanByIdAgentAsync(string idAgent);

    }
}
