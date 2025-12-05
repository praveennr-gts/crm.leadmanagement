using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerWebsiteSettingsBL : BaseBL, IBrokerWebsiteSettingsBL
	{
		private readonly IBrokerWebsiteSettingsDAL _brokerWebsiteSettingsDAL;
		private readonly int _idAppUser;

		public BrokerWebsiteSettingsBL(IBrokerWebsiteSettingsDAL brokerWebsiteSettingsDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_brokerWebsiteSettingsDAL = brokerWebsiteSettingsDAL;
			_idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
		}

		public async Task<BrokerWebsiteSeo> GetSeoAsync(bool isDefault = false)
			=> isDefault
				? Mapper.Map<BrokerWebsiteSeo>(await _brokerWebsiteSettingsDAL.GetDefaultSeoAsync(_idAppUser))
				: Mapper.Map<BrokerWebsiteSeo>(await _brokerWebsiteSettingsDAL.GetSeoAsync(_idAppUser));

		public async Task<bool> SetSeoAsync(BrokerWebsiteSeo seo)
			=> await _brokerWebsiteSettingsDAL.SetSeoAsync(_idAppUser, Mapper.Map<BrokerWebsiteSeoInfo>(seo)) > 0;

		public async Task<string> GetGoogleAnalyticsAsync()
			=> await _brokerWebsiteSettingsDAL.GetGoogleAnalyticsAsync(_idAppUser);

		public async Task<bool> SetGoogleAnalyticsAsync(string tagId)
			=> await _brokerWebsiteSettingsDAL.SetGoogleAnalyticsAsync(_idAppUser, tagId) > 0;

        public async Task<string> GetGoogleTagManagerAsync()
            => await _brokerWebsiteSettingsDAL.GetGoogleTagManagerAsync(_idAppUser);

        public async Task<bool> SetGoogleTagManagerAsync(string tagId)
            => await _brokerWebsiteSettingsDAL.SetGoogleTagManagerAsync(_idAppUser, tagId) > 0;

        public async Task<string> GetGoogleMapsAsync()
			=> await _brokerWebsiteSettingsDAL.GetGoogleMapsAsync(_idAppUser);

		public async Task<bool> SetGoogleMapsAsync(string apiKey)
			=> await _brokerWebsiteSettingsDAL.SetGoogleMapsAsync(_idAppUser, apiKey) > 0;
	}
}
