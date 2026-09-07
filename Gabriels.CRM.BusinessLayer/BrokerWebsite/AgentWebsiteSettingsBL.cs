using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class AgentWebsiteSettingsBL : BaseBL, IAgentWebsiteSettingsBL
	{
		private readonly IAgentWebsiteSettingsDAL _agentWebsiteSettingsDAL;
		private readonly int _idWebsite;
		private readonly int _idAppUser;

		public AgentWebsiteSettingsBL(IAgentWebsiteSettingsDAL agentWebsiteSettingsDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_agentWebsiteSettingsDAL = agentWebsiteSettingsDAL;
			_idWebsite = applicationUserProvider.GetApplicationUser().Website.ClientIdWebsite;
			_idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
		}

		public async Task<string> GetDefaultPayloadAsync()
			=> await _agentWebsiteSettingsDAL.GetDefaultPayloadAsync();

		public async Task<bool> ActivateAsync(string idAgent, bool isTeam, string email, string firstName, string lastName)
			=> await _agentWebsiteSettingsDAL.ActivateAsync(_idWebsite, idAgent, isTeam, email, firstName, lastName) > 0;

		public async Task<bool> DeActivateAsync(string idAgent)
			=> await _agentWebsiteSettingsDAL.DeActivateAsync(_idWebsite, idAgent) > 0;

        public async Task<AgentWebsitePlanData> GetAgentWebsitePlanByIdAgentAsync(string idAgent)
        {
            var result = await _agentWebsiteSettingsDAL.GetAgentWebsitePlanByIdAgentAsync(idAgent);
            return Mapper.Map<AgentWebsitePlanData>(result);
        }

		public async Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int? idCategory)
		{
			var result = await _agentWebsiteSettingsDAL.GetHomePageTemplatesAsync(_idAppUser, idCategory);
			return Mapper.Map<List<Template>>(result);
		}

		public async Task<Template> GetHomePageTemplateByIdAsync(int idTemplate)
		{
			var result = await _agentWebsiteSettingsDAL.GetHomePageTemplateByIdAsync(idTemplate);
			return Mapper.Map<Template>(result);
		}

		public async Task<int> SaveHomePageTemplateAsync(Template template)
			=> await _agentWebsiteSettingsDAL.SaveHomePageTemplateAsync(_idAppUser, Mapper.Map<TemplateInfo>(template));

		public async Task<bool> SetActiveHomePageTemplateAsync(int idTemplate)
			=> await _agentWebsiteSettingsDAL.SetActiveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<bool> RemoveHomePageTemplateAsync(int idTemplate)
			=> await _agentWebsiteSettingsDAL.RemoveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<Template> GetHomePageActiveTemplateAsync()
		{
			var result = await _agentWebsiteSettingsDAL.GetHomePageActiveTemplateAsync(_idAppUser);
			return Mapper.Map<Template>(result);
		}

		public async Task<bool> IsSaveButtonEnabledAsync()
			=> await _agentWebsiteSettingsDAL.IsSaveButtonEnabledAsync(_idAppUser);
	}
}
