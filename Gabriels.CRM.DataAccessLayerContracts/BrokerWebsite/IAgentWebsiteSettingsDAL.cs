using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
﻿using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IAgentWebsiteSettingsDAL
	{
		Task<string> GetDefaultPayloadAsync();

		Task<int> ActivateAsync(int idWebsite, string idAgent, bool isTeam, string email, string firstName, string lastName);

		Task<int> DeActivateAsync(int idWebsite, string idAgent);

		Task<AgentWebsitePlanDataInfo> GetAgentWebsitePlanByIdAgentAsync(string idAgent);

		Task<IEnumerable<TemplateInfo>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory);

		Task<TemplateInfo> GetHomePageTemplateByIdAsync(int idTemplate);

		Task<int> SaveHomePageTemplateAsync(int idAppUser, TemplateInfo template);

		Task<int> SetActiveHomePageTemplateAsync(int idAppUser, int idTemplate);

		Task<int> RemoveHomePageTemplateAsync(int idAppUser, int idTemplate);

		Task<TemplateInfo> GetHomePageActiveTemplateAsync(int idAppUser);

		Task<bool> IsSaveButtonEnabledAsync(int idAppUser);
	}
}
