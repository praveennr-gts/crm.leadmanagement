using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class AgentWebsiteSettingsBL : BaseBL, IAgentWebsiteSettingsBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAgentWebsiteSettingsDAL _agentWebsiteSettingsDAL;
		private readonly int _idWebsite;

		public AgentWebsiteSettingsBL(IAgentWebsiteSettingsDAL agentWebsiteSettingsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_agentWebsiteSettingsDAL = agentWebsiteSettingsDAL;
			_applicationUserProvider = applicationUserProvider;
			_idWebsite = _applicationUserProvider.GetApplicationUser().Website.ClientIdWebsite;
		}


		public async Task<string> GetDefaultPayloadAsync()
			=> await _agentWebsiteSettingsDAL.GetDefaultPayloadAsync();

		public async Task<bool> ActivateAsync(string idAgent, bool isTeam)
			=> await _agentWebsiteSettingsDAL.ActivateAsync(_idWebsite, idAgent, isTeam) > 0;

		public async Task<bool> DeActivateAsync(string idAgent)
			=> await _agentWebsiteSettingsDAL.DeActivateAsync(_idWebsite, idAgent) > 0;
	}
}
