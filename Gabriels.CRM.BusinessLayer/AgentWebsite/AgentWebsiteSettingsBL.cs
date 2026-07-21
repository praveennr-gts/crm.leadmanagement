using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class AgentWebsiteSettingsBL : BaseBL, IAgentWebsiteSettingsBL
    {
        private readonly IAgentWebsiteSettingsDAL _agentWebsiteSettingsDAL;
        private readonly int _idAppUser;

        public AgentWebsiteSettingsBL(IAgentWebsiteSettingsDAL agentWebsiteSettingsDAL,
            IApplicationUserProvider applicationUserProvider)
        {
            _agentWebsiteSettingsDAL = agentWebsiteSettingsDAL;
            _idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
        }

        public async Task<AgentWebsiteSeo> GetSeoAsync(bool isDefault = false)
            => isDefault
                ? Mapper.Map<AgentWebsiteSeo>(await _agentWebsiteSettingsDAL.GetDefaultSeoAsync(_idAppUser))
                : Mapper.Map<AgentWebsiteSeo>(await _agentWebsiteSettingsDAL.GetSeoAsync(_idAppUser));

        public async Task<bool> SetSeoAsync(AgentWebsiteSeo seo)
            => await _agentWebsiteSettingsDAL.SetSeoAsync(_idAppUser, Mapper.Map<AgentWebsiteSeoInfo>(seo)) > 0;

        public async Task<string> GetGoogleAnalyticsAsync()
            => await _agentWebsiteSettingsDAL.GetGoogleAnalyticsAsync(_idAppUser);

        public async Task<bool> SetGoogleAnalyticsAsync(string tagId)
            => await _agentWebsiteSettingsDAL.SetGoogleAnalyticsAsync(_idAppUser, tagId) > 0;

        public async Task<string> GetGoogleTagManagerAsync()
            => await _agentWebsiteSettingsDAL.GetGoogleTagManagerAsync(_idAppUser);

        public async Task<bool> SetGoogleTagManagerAsync(string tagId)
            => await _agentWebsiteSettingsDAL.SetGoogleTagManagerAsync(_idAppUser, tagId) > 0;

        public async Task<string> GetGoogleMapsAsync()
            => await _agentWebsiteSettingsDAL.GetGoogleMapsAsync(_idAppUser);

        public async Task<bool> SetGoogleMapsAsync(string apiKey)
            => await _agentWebsiteSettingsDAL.SetGoogleMapsAsync(_idAppUser, apiKey) > 0;

        #region Agent's Website Design Studio - Settings - Domain Name tab

        public async Task<bool> GetDomainStatusCheckAsync()
	        => await _agentWebsiteSettingsDAL.GetDomainStatusCheckAsync(_idAppUser);

        public async Task<AgentDomain> GetDomainNameAsync()
	        => Mapper.Map<AgentDomain>(await _agentWebsiteSettingsDAL.GetDomainNameAsync(_idAppUser));

		public async Task<bool> SetDomainNameAsync(string domainName) 
			=> await _agentWebsiteSettingsDAL.SetDomainNameAsync(_idAppUser, domainName) > 0;


		public async Task<string> GetSslTicketStatusAsync()
        {
	        var status = (SSLTicketStatus)await _agentWebsiteSettingsDAL.GetSslTicketStatusAsync(_idAppUser);
	        return status.GetEnumDescription();
        }

        public async Task<bool> GetSslIsAddedStatusAsync()
	        => await _agentWebsiteSettingsDAL.GetSslIsAddedStatusAsync(_idAppUser);

        public async Task<bool> SetSslCertificateAsync(bool isSslAdded)
	        => await _agentWebsiteSettingsDAL.SetSslCertificateAsync(_idAppUser, isSslAdded) > 0;

        #endregion Agent's Website Design Studio - Settings - Domain Name tab
	}
}
