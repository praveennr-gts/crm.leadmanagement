using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IAgentWebsiteSettingsBL
	{
		Task<string> GetDefaultPayloadAsync();

		Task<bool> ActivateAsync(string idAgent, bool isTeam, string email, string firstName, string lastName);

        Task<bool> DeActivateAsync(string idAgent);

		Task<AgentWebsitePlanData> GetAgentWebsitePlanByIdAgentAsync(string idAgent);

		Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int? idCategory);

		Task<Template> GetHomePageTemplateByIdAsync(int idTemplate);

		Task<int> SaveHomePageTemplateAsync(Template template);

		Task<bool> SetActiveHomePageTemplateAsync(int idTemplate);

		Task<bool> RemoveHomePageTemplateAsync(int idTemplate);

		Task<Template> GetHomePageActiveTemplateAsync();

		Task<bool> IsSaveButtonEnabledAsync();
	}
}
